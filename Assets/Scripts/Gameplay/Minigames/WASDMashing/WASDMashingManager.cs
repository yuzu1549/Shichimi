using UnityEngine;
using Cysharp.Threading.Tasks;
using UnityEngine.InputSystem;

namespace GamePlay.Minigames.WASDMashing
{
    public class WASDMashingManager : MonoBehaviour
    {
        [SerializeField] private WASDMashingUI wasdMashingUI;
        [SerializeField] private int countdownTime = 3;
        [SerializeField] private float gameTime = 10f;
        private int pressCount = 0;
        private static readonly Key[] keyOrder = { Key.W, Key.A, Key.S, Key.D };
        private int nextKeyIndex;

        public int CountdownTime => countdownTime;
        public int PressCount => pressCount;
        public float GameTime => gameTime;

        /// <summary>
        /// ゲーム開始ボタンが押されたときの処理
        /// </summary>
        public void OnStartButtonClicked()
        {
            StartGame().Forget();
        }

        /// <summary>
        /// ゲーム開始後の処理
        /// </summary>
        /// <returns></returns>
        async public UniTask StartGame()
        {
            pressCount = 0;
            nextKeyIndex = 0;
            wasdMashingUI.UpdateWASDPanel(nextKeyIndex);
            await wasdMashingUI.StartGame();

            float remainingTime = gameTime;
            wasdMashingUI.UpdateInGameCountdown(remainingTime);

            while (remainingTime > 0f)
            {
                await UniTask.NextFrame();

                remainingTime = Mathf.Max(0f, remainingTime - Time.deltaTime);
                wasdMashingUI.UpdateInGameCountdown(remainingTime);

                if (remainingTime <= 0f || Keyboard.current == null)
                {
                    continue;
                }

                // 現在のフレームで押されたキーが期待されるキーと一致するかを確認
                Key expectedKey = keyOrder[nextKeyIndex];
                if (!Keyboard.current[expectedKey].wasPressedThisFrame)
                {
                    continue;
                }

                // 期待されるキーが押された場合、カウントを増やし、次のキーに進む
                pressCount++;
                wasdMashingUI.UpdateCount();
                nextKeyIndex = (nextKeyIndex + 1) % keyOrder.Length;
                wasdMashingUI.UpdateWASDPanel(nextKeyIndex);
            }

            EndGame();
        }

        /// <summary>
        /// ゲーム終了後の処理
        /// </summary>
        /// <returns></returns>
        public void EndGame()
        {
            wasdMashingUI.EndGame().Forget();
        }
    }
}