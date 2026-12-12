using UnityEngine;
using UnityEngine.InputSystem;

namespace GamePlay.Minigames.IceBoat
{
    /// <summary>
    /// 自機（ボート）の操作を担当する．
    /// WASD の方向へ力を加え，Rigidbody2D の慣性で氷の上を滑るように動かす．
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class IceBoatController : MonoBehaviour
    {
        [Header("移動の手触り")]
        [Tooltip("キーを押している間に加える力．大きいほど加速が速い．")]
        [SerializeField] private float moveForce = 8f;

        [Tooltip("最高速度．これ以上は速くならない．")]
        [SerializeField] private float maxSpeed = 6f;

        [Tooltip("自然に減速する強さ（Rigidbody2D の Linear Damping に反映）．小さいほどよく滑る．")]
        [SerializeField] private float linearDamping = 0.3f;

        private Rigidbody2D boatRigidbody;
        private Vector2 moveInput;

        /// <summary>現在操作を受け付けているか．</summary>
        public bool IsControllable { get; private set; }

        /// <summary>素材を回収できる状態か．操作できる間だけ回収できる．</summary>
        public bool CanCollect => IsControllable;

        /// <summary>現在の位置（物理演算上の位置）．</summary>
        public Vector2 Position => boatRigidbody.position;

        private void Awake()
        {
            boatRigidbody = GetComponent<Rigidbody2D>();

            // プロジェクトの重力は下向きに設定されているため，見下ろし型のこのゲームでは重力を無効にする．
            boatRigidbody.gravityScale = 0f;
            // 壁などに当たって回転しないように固定する．
            boatRigidbody.freezeRotation = true;
            boatRigidbody.linearDamping = linearDamping;
        }

        private void Update()
        {
            // 入力の読み取りは毎フレーム行い，力を加えるのは FixedUpdate で行う．
            // 物理の更新間隔（FixedUpdate）と描画の更新間隔（Update）が違うため，こう分けるのが定石．
            moveInput = IsControllable ? ReadMoveInput() : Vector2.zero;
        }

        private void FixedUpdate()
        {
            if (!IsControllable)
            {
                return;
            }

            boatRigidbody.AddForce(moveInput * moveForce);
            ClampSpeed();
        }

        /// <summary>
        /// 操作の受け付けを切り替える．
        /// </summary>
        /// <param name="controllable">true で操作可能にする．</param>
        public void SetControllable(bool controllable)
        {
            IsControllable = controllable;

            if (!controllable)
            {
                moveInput = Vector2.zero;
            }
        }

        /// <summary>
        /// 指定位置へ移動させ，速度を0にする．リスポーンやゲーム開始時に使う．
        /// </summary>
        /// <param name="position">移動先の位置．</param>
        public void ResetTo(Vector2 position)
        {
            boatRigidbody.position = position;
            transform.position = position;
            boatRigidbody.linearVelocity = Vector2.zero;
        }

        /// <summary>
        /// WASD の入力を方向ベクトルとして読み取る．
        /// </summary>
        /// <returns>長さが最大1の方向ベクトル．</returns>
        private Vector2 ReadMoveInput()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return Vector2.zero;
            }

            Vector2 input = Vector2.zero;
            if (keyboard.wKey.isPressed)
            {
                input.y += 1f;
            }

            if (keyboard.sKey.isPressed)
            {
                input.y -= 1f;
            }

            if (keyboard.dKey.isPressed)
            {
                input.x += 1f;
            }

            if (keyboard.aKey.isPressed)
            {
                input.x -= 1f;
            }

            // 斜め入力で速くならないよう，長さを1に揃える．
            return input.normalized;
        }

        /// <summary>
        /// 速度が最高速度を超えないように制限する．
        /// </summary>
        private void ClampSpeed()
        {
            Vector2 velocity = boatRigidbody.linearVelocity;
            if (velocity.sqrMagnitude > maxSpeed * maxSpeed)
            {
                boatRigidbody.linearVelocity = velocity.normalized * maxSpeed;
            }
        }

        private void OnValidate()
        {
            moveForce = Mathf.Max(0f, moveForce);
            maxSpeed = Mathf.Max(0.1f, maxSpeed);
            linearDamping = Mathf.Max(0f, linearDamping);

            // 再生中に Inspector で値を変えたとき，すぐ手触りに反映させる．
            if (boatRigidbody != null)
            {
                boatRigidbody.linearDamping = linearDamping;
            }
        }
    }
}
