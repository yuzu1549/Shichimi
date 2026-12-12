using UnityEngine;

namespace GamePlay.Minigames.CatchGame
{
    public class CatchGameBallSpawner : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D ballPrefab;
        [SerializeField] private Vector2 horizontalRange = new Vector2(-7.5f, 7.5f);
        [SerializeField, Min(0.1f)] private float spawnInterval = 0.7f;
        [SerializeField, Min(0.1f)] private float ballLifetime = 5f;

        private void OnEnable()
        {
            if (ballPrefab == null)
            {
                Debug.LogError("Ball Prefab Çê›íËÇµÇƒÇ≠ÇæÇ≥Ç¢ÅB", this);
                return;
            }

            InvokeRepeating(nameof(SpawnBall), 0f, spawnInterval);
        }

        private void OnDisable()
        {
            CancelInvoke(nameof(SpawnBall));
        }

        private void SpawnBall()
        {
            float offsetX = Random.Range(horizontalRange.x, horizontalRange.y);
            Vector3 position = transform.position + Vector3.right * offsetX;

            Rigidbody2D ball = Instantiate(ballPrefab, position, Quaternion.identity);
            Destroy(ball.gameObject, ballLifetime);
        }
    }
}