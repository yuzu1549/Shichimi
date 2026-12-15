using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace GamePlay.Minigames.IceBoat
{
    /// <summary>
    /// 氷ボート風ミニゲームの進行を担当する．
    /// 開始ボタン → カウントダウン → 本編 → 終了演出 → 結果表示 の流れを管理し，
    /// 終了時に回収数（スコア）を GameFinished イベントで外部へ通知する．
    /// </summary>
    public class IceBoatManager : MonoBehaviour
    {
        [Header("参照")]
        [SerializeField] private IceBoatUI iceBoatUI;
        [SerializeField] private IceBoatController boat;
        [SerializeField] private IceBoatFallHandler fallHandler;
        [SerializeField] private SpiceSpawner spawner;
        [SerializeField] private IceBoatField field;

        [Header("時間の設定（秒）")]
        [Tooltip("開始前のカウントダウン秒数．")]
        [SerializeField] private int countdownTime = 3;
        [Tooltip("本編の制限時間．")]
        [SerializeField] private float gameTime = 15f;
        [Tooltip("終了表示（Finish!!）を出しておく時間．")]
        [SerializeField] private float finishDisplayTime = 2f;

        private bool isRunning;

        /// <summary>現在のスコア（回収した素材の個数）．</summary>
        public int Score { get; private set; }

        /// <summary>
        /// ゲームが終了し，結果が確定したときに通知する．引数はスコア（回収した個数）．
        /// ミニゲームを統合する側は，このイベントを購読してスコアを受け取る．
        /// </summary>
        public event Action<int> GameFinished;

        private void OnEnable()
        {
            spawner.PickupCollected += HandlePickupCollected;
        }

        private void OnDisable()
        {
            spawner.PickupCollected -= HandlePickupCollected;
        }

        private void Start()
        {
            // 開始ボタンが押されるまでは動かせない状態で待つ．
            boat.SetControllable(false);
            boat.ResetTo(field.Center);
        }

        /// <summary>
        /// 開始ボタンが押されたときの処理．Button の OnClick に登録する．
        /// </summary>
        public void OnStartButtonClicked()
        {
            // オブジェクトが破棄されたら（シーン移動など），進行中の待ち処理も止まるようにする．
            RunGameAsync(this.GetCancellationTokenOnDestroy()).Forget();
        }

        /// <summary>
        /// ゲーム1回分の流れ．
        /// </summary>
        private async UniTaskVoid RunGameAsync(CancellationToken token)
        {
            // 連打などで二重に始まらないようにする．
            if (isRunning)
            {
                return;
            }

            isRunning = true;

            try
            {
                PrepareGame();
                await iceBoatUI.PlayCountdownAsync(countdownTime, token);

                BeginPlay();
                await RunTimerAsync(token);
                EndPlay();

                await iceBoatUI.PlayFinishAsync(finishDisplayTime, token);
                iceBoatUI.ShowResult(Score);
            }
            catch (OperationCanceledException)
            {
                // シーン移動などで中断された場合は，結果を通知せずに終える．
                return;
            }
            finally
            {
                isRunning = false;
            }

            GameFinished?.Invoke(Score);
        }

        /// <summary>
        /// 開始前の準備．スコアと配置を初期状態に戻す．
        /// </summary>
        private void PrepareGame()
        {
            Score = 0;
            boat.SetControllable(false);
            boat.ResetTo(field.Center);
            spawner.ClearAll();
            spawner.SpawnInitial();

            iceBoatUI.ShowGameScreen();
            iceBoatUI.UpdateScore(Score);
            iceBoatUI.UpdateRemainingTime(gameTime);
        }

        /// <summary>
        /// 本編の開始．操作・落下判定・追加出現を有効にする．
        /// </summary>
        private void BeginPlay()
        {
            boat.SetControllable(true);
            fallHandler.StartDetection();
            spawner.StartSpawning(gameTime);
        }

        /// <summary>
        /// 本編の制限時間を数える．
        /// </summary>
        private async UniTask RunTimerAsync(CancellationToken token)
        {
            float remainingTime = gameTime;
            while (remainingTime > 0f)
            {
                await UniTask.NextFrame(token);
                remainingTime = Mathf.Max(0f, remainingTime - Time.deltaTime);
                iceBoatUI.UpdateRemainingTime(remainingTime);
            }
        }

        /// <summary>
        /// 本編の終了．操作・落下判定・追加出現を止める．
        /// </summary>
        private void EndPlay()
        {
            boat.SetControllable(false);
            fallHandler.StopDetection();
            spawner.StopSpawning();
        }

        /// <summary>
        /// 素材が回収されたときの処理．
        /// </summary>
        private void HandlePickupCollected()
        {
            Score++;
            iceBoatUI.UpdateScore(Score);
        }

        private void OnValidate()
        {
            countdownTime = Mathf.Max(0, countdownTime);
            gameTime = Mathf.Max(1f, gameTime);
            finishDisplayTime = Mathf.Max(0f, finishDisplayTime);
        }
    }
}
