using UnityEngine;

namespace GamePlay.Minigames.IceBoat
{
    /// <summary>
    /// 円形フィールドの範囲を表す．
    /// 「位置がフィールドの内側か」の判定と，フィールド内のランダムな位置の取得を担当する．
    /// フィールドの中心はこのオブジェクトの位置とする．
    /// </summary>
    public class IceBoatField : MonoBehaviour
    {
        [Header("フィールドの大きさ")]
        [Tooltip("フィールドの半径（ワールド単位）．見た目の円の大きさと合わせること．")]
        [SerializeField] private float radius = 4f;

        /// <summary>フィールドの中心座標．</summary>
        public Vector2 Center => transform.position;

        /// <summary>フィールドの半径．</summary>
        public float Radius => radius;

        /// <summary>
        /// 指定した位置がフィールドの内側にあるかを返す．
        /// </summary>
        /// <param name="position">判定する位置．</param>
        /// <returns>内側（円周上を含む）なら true．</returns>
        public bool Contains(Vector2 position)
        {
            // 平方根の計算を避けるため，距離の2乗どうしで比較する．
            return (position - Center).sqrMagnitude <= radius * radius;
        }

        /// <summary>
        /// フィールド内のランダムな位置を返す．
        /// </summary>
        /// <param name="edgeMargin">外周から内側へ空ける距離．端ぎりぎりに置かないために使う．</param>
        /// <returns>ランダムな位置．</returns>
        public Vector2 GetRandomPoint(float edgeMargin)
        {
            float usableRadius = Mathf.Max(0f, radius - edgeMargin);
            return Center + Random.insideUnitCircle * usableRadius;
        }

        private void OnValidate()
        {
            // Inspector で負の値を入れられないようにする．
            radius = Mathf.Max(0.1f, radius);
        }

        private void OnDrawGizmos()
        {
            // Scene ビューに判定用の円を表示し，見た目の円とずれていないか確認できるようにする．
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}
