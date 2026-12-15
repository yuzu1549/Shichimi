using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace GamePlay.Minigames.IceBoat
{
    /// <summary>
    /// 自機の落下を担当する．
    /// 自機の中心がフィールドの外に出たら落下とし，一定時間操作不能にしてから中央へ復活させる．
    /// </summary>
    public class IceBoatFallHandler : MonoBehaviour
    {
        [Header("参照")]
        [SerializeField] private IceBoatController boat;
        [SerializeField] private IceBoatField field;

        [Header("落下の設定")]
        [Tooltip("落下してから復活するまでの操作不能時間（秒）．")]
        [SerializeField] private float stunDuration = 1.5f;

        private bool isDetecting;
        private bool isFalling;
        private Vector3 boatDefaultScale;
        private CancellationTokenSource fallCancellation;

        /// <summary>落下したときに通知する．</summary>
        public event Action Fell;

        /// <summary>復活したときに通知する．</summary>
        public event Action Respawned;

        private void Awake()
        {
            boatDefaultScale = boat.transform.localScale;
        }

        private void FixedUpdate()
        {
            if (!isDetecting || isFalling)
            {
                return;
            }

            if (!field.Contains(boat.Position))
            {
                FallAsync().Forget();
            }
        }

        private void OnDestroy()
        {
            CancelFall();
        }

        /// <summary>
        /// 落下判定を開始する．ゲーム開始時に呼ぶ．
        /// </summary>
        public void StartDetection()
        {
            isDetecting = true;
        }

        /// <summary>
        /// 落下判定を止める．落下中なら演出を中断し，見た目を元に戻す．ゲーム終了時に呼ぶ．
        /// </summary>
        public void StopDetection()
        {
            isDetecting = false;
            CancelFall();
            isFalling = false;
            boat.transform.localScale = boatDefaultScale;
        }

        /// <summary>
        /// 落下から復活までの一連の流れ．
        /// </summary>
        private async UniTaskVoid FallAsync()
        {
            isFalling = true;
            boat.SetControllable(false);
            Fell?.Invoke();

            // 途中でゲームが終わったとき（StopDetection）や，オブジェクトが消えたときに中断できるようにする．
            fallCancellation = CancellationTokenSource.CreateLinkedTokenSource(
                this.GetCancellationTokenOnDestroy());
            CancellationToken token = fallCancellation.Token;

            try
            {
                await PlayShrinkAsync(token);
            }
            catch (OperationCanceledException)
            {
                // 中断された場合は復活させない．後片付けは StopDetection 側で行う．
                return;
            }

            // 最後まで再生できたので，使い終わった中断用の仕組みを片付ける．
            CancelFall();

            boat.transform.localScale = boatDefaultScale;
            boat.ResetTo(field.Center);
            boat.SetControllable(true);
            isFalling = false;
            Respawned?.Invoke();
        }

        /// <summary>
        /// 操作不能時間のあいだ，自機を少しずつ小さくして「落ちていく」ように見せる．
        /// </summary>
        private async UniTask PlayShrinkAsync(CancellationToken token)
        {
            float elapsed = 0f;
            while (elapsed < stunDuration)
            {
                await UniTask.NextFrame(token);
                elapsed += Time.deltaTime;

                float progress = Mathf.Clamp01(elapsed / stunDuration);
                boat.transform.localScale = Vector3.Lerp(boatDefaultScale, Vector3.zero, progress);
            }
        }

        /// <summary>
        /// 進行中の落下演出があれば中断する．
        /// </summary>
        private void CancelFall()
        {
            if (fallCancellation == null)
            {
                return;
            }

            fallCancellation.Cancel();
            fallCancellation.Dispose();
            fallCancellation = null;
        }

        private void OnValidate()
        {
            stunDuration = Mathf.Max(0f, stunDuration);
        }
    }
}
