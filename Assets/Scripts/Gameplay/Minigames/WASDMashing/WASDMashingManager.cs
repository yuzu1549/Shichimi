using UnityEngine;
using Cysharp.Threading.Tasks;
using UnityEngine.InputSystem;

namespace GamePlay.Minigames.WASDMashing
{
    public class WASDMashingManager : MonoBehaviour
    {
        [Header("UIスクリプト")]
        [SerializeField] private WASDMashingUI wasdMashingUI;
        [Header("カウントダウン時間")]
        [SerializeField] private int countdownTime = 3;
        [Header("ゲーム時間")]
        [SerializeField] private float gameTime = 10f;
        [Header("ミスペナルティ時間(ms)")]
        [SerializeField] private int missPenaltyTime = 200;
        private int pressCount = 0;
        private static readonly Key[] keyOrder = { Key.W, Key.A, Key.S, Key.D };
        private int nextKeyIndex;

        public int CountdownTime => countdownTime;
        public int PressCount => pressCount;
        public float GameTime => gameTime;
        public int MissPenaltyTime => missPenaltyTime;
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

            float remainingTime = gameTime; // ゲーム時間の残り時間
            float penaltyEndTime = 0f;
            wasdMashingUI.UpdateInGameCountdown(remainingTime);

            while (remainingTime > 0f)
            {
                await UniTask.NextFrame();

                // 残り時間の更新
                remainingTime = Mathf.Max(0f, remainingTime - Time.deltaTime);
                wasdMashingUI.UpdateInGameCountdown(remainingTime);

                // ペナルティ時間中はキー入力を無視
                if (remainingTime <= 0f || Keyboard.current == null || Time.time < penaltyEndTime)
                {
                    continue;
                }

                // 期待されるキーと押されたキーの判定
                Key expectedKey = keyOrder[nextKeyIndex];
                bool wrongKeyPressed = false;
                foreach (Key key in keyOrder)
                {
                    if (key != expectedKey && Keyboard.current[key].wasPressedThisFrame)
                    {
                        wrongKeyPressed = true;
                        break;
                    }
                }

                // 間違ったキーが押された場合、ペナルティ時間を設定して次のフレームへ
                if (wrongKeyPressed)
                {
                    penaltyEndTime = Time.time + Mathf.Max(0, missPenaltyTime) / 1000f;
                    continue;
                }

                if (!Keyboard.current[expectedKey].wasPressedThisFrame)
                {
                    continue;
                }

                // 正しいキーが押された場合、カウントを増やし、次のキーに進む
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
