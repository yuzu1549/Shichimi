using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace GamePlay.Minigames.IceBoat
{
    /// <summary>
    /// 氷ボート風ミニゲームの画面表示を担当する．
    /// 表示するだけで，ゲームの進行は IceBoatManager が決める．
    /// </summary>
    public class IceBoatUI : MonoBehaviour
    {
        [Header("画面のまとまり")]
        [Tooltip("開始ボタンなど，開始前に表示するもの．")]
        [SerializeField] private GameObject startPanel;
        [Tooltip("残り時間やスコアなど，ゲーム中に表示するもの．")]
        [SerializeField] private GameObject gamePanel;
        [Tooltip("結果表示．")]
        [SerializeField] private GameObject resultPanel;

        [Header("テキスト")]
        [SerializeField] private TMP_Text countdownText;
        [SerializeField] private TMP_Text remainingTimeText;
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text resultText;

        [Header("演出")]
        [Tooltip("「GO!」を表示しておく時間（秒）．")]
        [SerializeField] private float goDisplayTime = 0.5f;

        private void Awake()
        {
            ShowStartScreen();
        }

        /// <summary>
        /// 開始前の画面を表示する．
        /// </summary>
        public void ShowStartScreen()
        {
            startPanel.SetActive(true);
            gamePanel.SetActive(false);
            resultPanel.SetActive(false);
            countdownText.gameObject.SetActive(false);
        }

        /// <summary>
        /// ゲーム中の画面を表示する．
        /// </summary>
        public void ShowGameScreen()
        {
            startPanel.SetActive(false);
            gamePanel.SetActive(true);
            resultPanel.SetActive(false);
        }

        /// <summary>
        /// 開始前のカウントダウンを表示する．「GO!」が出た時点で終わる．
        /// </summary>
        /// <param name="seconds">数える秒数．</param>
        /// <param name="token">中断用の合図．</param>
        public async UniTask PlayCountdownAsync(int seconds, CancellationToken token)
        {
            countdownText.gameObject.SetActive(true);
            countdownText.color = Color.red;

            for (int t = seconds; t > 0; t--)
            {
                countdownText.text = $"{t}";
                await UniTask.Delay(TimeSpan.FromSeconds(1f), cancellationToken: token);
            }

            countdownText.text = "GO!";
            countdownText.color = Color.green;

            // 「GO!」は少しだけ見せて消す．ゲーム本編はこの表示を待たずに始める．
            HideCountdownAfterDelayAsync(goDisplayTime, token).Forget();
        }

        /// <summary>
        /// 終了表示を出し，指定時間待つ．
        /// </summary>
        /// <param name="displayTime">表示しておく時間（秒）．</param>
        /// <param name="token">中断用の合図．</param>
        public async UniTask PlayFinishAsync(float displayTime, CancellationToken token)
        {
            countdownText.gameObject.SetActive(true);
            countdownText.color = Color.red;
            countdownText.text = "Finish!!";

            await UniTask.Delay(TimeSpan.FromSeconds(displayTime), cancellationToken: token);

            countdownText.gameObject.SetActive(false);
        }

        /// <summary>
        /// 残り時間の表示を更新する．
        /// </summary>
        public void UpdateRemainingTime(float remainingTime)
        {
            remainingTimeText.text = $"{remainingTime:F1}";
        }

        /// <summary>
        /// スコアの表示を更新する．
        /// </summary>
        public void UpdateScore(int score)
        {
            scoreText.text = $"Spice: {score}";
        }

        /// <summary>
        /// 結果画面を表示する．
        /// </summary>
        public void ShowResult(int score)
        {
            gamePanel.SetActive(false);
            resultPanel.SetActive(true);
            resultText.text = $"Spice: {score}";

            // もう一度遊べるよう，開始ボタンを再表示する．
            startPanel.SetActive(true);
        }

        /// <summary>
        /// 少し待ってからカウントダウン表示を消す．
        /// </summary>
        private async UniTaskVoid HideCountdownAfterDelayAsync(float delay, CancellationToken token)
        {
            bool canceled = await UniTask.Delay(TimeSpan.FromSeconds(delay), cancellationToken: token)
                .SuppressCancellationThrow();
            if (canceled)
            {
                return;
            }

            // 待っている間に終了表示へ切り替わっていたら消さない．
            if (countdownText.text == "GO!")
            {
                countdownText.gameObject.SetActive(false);
            }
        }
    }
}
