using UnityEngine;
using Cysharp.Threading.Tasks;
using TMPro;
using System;
using System.Threading;

namespace GamePlay.Minigames.CatchGame
{
    public class CatchGameUI : MonoBehaviour
    {
        [SerializeField] private GameObject startPanel;
        [SerializeField] private GameObject startButton;
        [SerializeField] private TMP_Text countdownText;

        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text timeText;

        private void Awake()
        {
            //リトライ用に初期化処理
            startButton.SetActive(true);
            startPanel.SetActive(true);
            countdownText.gameObject.SetActive(false);
        }

        //開始用
        public async UniTask CountdownAsync(
            int countdownTime, CancellationToken token)
        {
            startPanel.SetActive(false);
            countdownText.gameObject.SetActive(true);

            for (int i = countdownTime; i > 0; i--)
            {
                countdownText.text = i.ToString();

                await UniTask.Delay(
                    TimeSpan.FromSeconds(1),
                    cancellationToken: token);
            }

            countdownText.text = "<color=red>START!</color>";

            await UniTask.Delay(
                TimeSpan.FromSeconds(1),
                cancellationToken: token);

            countdownText.gameObject.SetActive(false);
        }

        //スコア表示
        public void UpdateScore(int count)
        {
            scoreText.text = $"Score: {count}";
        }

        public void UpdateTime(float seconds)
        {
            timeText.text = $"Time: {seconds:F1}";
        }

        public void ShowEndScreen()
        {
            startButton.SetActive(false);
            startPanel.SetActive(true);
        }
    }
}