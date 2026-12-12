using System;
using UnityEngine;

namespace GamePlay.Minigames.IceBoat
{
    /// <summary>
    /// フィールドに置かれる素材（香辛料）1個分．
    /// 自機が触れたら回収されたことを通知し，自分自身を消す．
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class SpicePickup : MonoBehaviour
    {
        /// <summary>回収されたときに通知する．引数は回収された素材自身．</summary>
        public event Action<SpicePickup> Collected;

        private bool isCollected;

        private void Reset()
        {
            // コンポーネントを付けたとき，Collider2D を自動でトリガー（すり抜けて接触だけ検知する設定）にする．
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (isCollected)
            {
                return;
            }

            // 自機の Collider が子オブジェクトに付いていても見つけられるよう，親方向にも探す．
            IceBoatController boat = other.GetComponentInParent<IceBoatController>();
            if (boat == null || !boat.CanCollect)
            {
                return;
            }

            // 同じフレームで2回数えないよう，先に回収済みにする．
            isCollected = true;
            Collected?.Invoke(this);
            Destroy(gameObject);
        }
    }
}
