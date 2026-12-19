using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GamePlay.Minigames.CatchGame
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(PlayerInput))]
    public class CatchGameBasket : MonoBehaviour
    {
        private const float HorizontalLimit = 5.15f;
        private const string BallTag = "CatchGameBall";

        [SerializeField, Min(0f)] private float moveSpeed = 8f;

        private Rigidbody2D body;
        private InputAction moveAction;
        private float horizontalInput;

        public event Action<int> OnBallCaught;

        public int CaughtCount { get; private set; }

        private void Start()
        {
            body = GetComponent<Rigidbody2D>();
            moveAction = GetComponent<PlayerInput>().actions.FindAction("Player/Move", true);
        }

        private void Update()
        {
            horizontalInput = moveAction.ReadValue<Vector2>().x;
        }

        private void FixedUpdate()
        {
            Vector2 position = body.position;
            position.x += horizontalInput * moveSpeed * Time.fixedDeltaTime;
            position.x = Mathf.Clamp(position.x, -HorizontalLimit, HorizontalLimit);
            body.MovePosition(position);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            Rigidbody2D ball = other.attachedRigidbody;
            if (!isActiveAndEnabled || ball == null || !ball.simulated || !ball.CompareTag(BallTag))
            {
                return;
            }

            ball.simulated = false;
            CaughtCount++;
            OnBallCaught?.Invoke(CaughtCount);
            Destroy(ball.gameObject);
        }
    }
}
