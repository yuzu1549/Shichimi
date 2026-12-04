using UnityEngine;
using Cysharp.Threading.Tasks;
using TMPro;
using System;
using UnityEngine.UI;
using System.Collections.Generic;

namespace GamePlay.Minigames.WASDMashing
{
    public class WASDMashingUI : MonoBehaviour
    {
        [Header("WASDMashingManager")]
        [SerializeField] private WASDMashingManager wasdMashingManager;

        [Header("UIオブジェクト")]
        [SerializeField] private GameObject wasdMashingUI;
        [SerializeField] private GameObject wasdMashingResultUI;

        [Header("WASDパネル")]
        [SerializeField] private List<Image> wasdPanel;

        [Header("各種テキスト")]
        [SerializeField] private TMP_Text startCountdownText;
        [SerializeField] private TMP_Text inGameCountdownText;
        [SerializeField] private TMP_Text pressCountText;
        [SerializeField] private TMP_Text finishText;
        [SerializeField] private TMP_Text resultText;

        void Awake()
        {
            wasdMashingUI.SetActive(false);
            wasdMashingResultUI.SetActive(false);
            inGameCountdownText.gameObject.SetActive(false);
        }

        /// <summary>
        /// ゲーム開始後のUIの流れを制御
        /// </summary>
        /// <returns></returns>
        async public UniTask StartGame()
        {
            int countdownTime = wasdMashingManager.CountdownTime;
            float gameTime = wasdMashingManager.GameTime;
            wasdMashingUI.SetActive(true);
            wasdMashingResultUI.SetActive(false);
            inGameCountdownText.gameObject.SetActive(false);

            // 開始前カウントダウンの表示
            startCountdownText.color = Color.red;
            for (int t = countdownTime; t > 0; t -= 1)
            {
                startCountdownText.text = $"{t}";
                await UniTask.Delay(TimeSpan.FromSeconds(1f));
            }

            // ゲームスタートの表示
            startCountdownText.text = "GO!";
            startCountdownText.color = Color.green;
            inGameCountdownText.gameObject.SetActive(true);
            inGameCountdownText.color = Color.red;
        }

        /// <summary>
        /// ゲーム中のカウントダウンの表示
        /// </summary>
        public void UpdateInGameCountdown(float time)
        {
            inGameCountdownText.text = $"{time:F1}";
        }

        /// <summary>
        /// WASDパネルのUIを更新する
        /// </summary>
        /// <param name="nextKeyIndex"></param>
        public void UpdateWASDPanel(int nextKeyIndex)
        {
            for (int i = 0; i < wasdPanel.Count; i++)
            {
                if (i == nextKeyIndex)
                {
                    wasdPanel[i].color = Color.green; // 次に押すべきキーを緑色にする
                }
                else
                {
                    wasdPanel[i].color = Color.white; // 他のキーは白色に戻す
                }
            }
        }

        /// <summary>
        /// カウントの更新処理
        /// </summary>
        public void UpdateCount()
        {
            pressCountText.SetText($"Press Count: {wasdMashingManager.PressCount}");
        }

        /// <summary>
        /// ゲーム終了後のUIの流れを制御
        /// </summary>
        /// <returns></returns>
        async public UniTask EndGame()
        {
            startCountdownText.color = Color.red;
            startCountdownText.text = "Finish!!";

            await UniTask.Delay(TimeSpan.FromSeconds(2f));

            wasdMashingUI.SetActive(false);
            wasdMashingResultUI.SetActive(true);

            resultText.text = $"Press Count: {wasdMashingManager.PressCount}";
        }
    }
}
