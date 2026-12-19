using UnityEngine;
using Cysharp.Threading.Tasks;

namespace GamePlay.Minigames.CatchGame
{
    public class CatchGameManager : MonoBehaviour
    {
        [SerializeField] private CatchGameUI catchGameUI;
        [SerializeField] private CatchGameBallSpawner ballSpawner;
        [SerializeField] private CatchGameBasket basket;
        [SerializeField] private int countdownTime = 3;
        [SerializeField, Min(1)] private int gameTime = 20;

        private bool hasStarted;

        private void Start()
        {
            catchGameUI.UpdateTime(gameTime);
        }

        private void OnEnable()
        {
            basket.OnBallCaught += catchGameUI.UpdateScore;
            catchGameUI.UpdateScore(basket.CaughtCount);
        }

        private void OnDisable()
        {
            basket.OnBallCaught -= catchGameUI.UpdateScore;
        }

        public void ButtonClicked()
        {
            if (hasStarted)
            {
                return;
            }

            hasStarted = true;
            StartGameAsync().Forget();
        }

        private async UniTask StartGameAsync()
        {
            // カウントダウンが終わるまで待機
            await catchGameUI.CountdownAsync(
                countdownTime, destroyCancellationToken);

            // ゲーム開始
            basket.enabled = true;
            ballSpawner.enabled = true;

            float endTime = Time.time + gameTime;
            float remainingTime = gameTime;
            while (remainingTime > 0f)
            {
                await UniTask.NextFrame(PlayerLoopTiming.EarlyUpdate, destroyCancellationToken);

                float seconds = Mathf.Max(0f, endTime - Time.time);
                seconds = Mathf.Ceil(seconds * 10f) / 10f;
                if (seconds != remainingTime)
                {
                    remainingTime = seconds;
                    catchGameUI.UpdateTime(remainingTime);
                }
            }

            EndGame();
        }

        private void EndGame()
        {
            basket.enabled = false;
            ballSpawner.enabled = false;

            foreach (GameObject ball in GameObject.FindGameObjectsWithTag("CatchGameBall"))
            {
                if (ball.scene == gameObject.scene)
                {
                    ball.GetComponent<Rigidbody2D>().simulated = false;
                }
            }

            catchGameUI.ShowEndScreen();
        }
    }
}