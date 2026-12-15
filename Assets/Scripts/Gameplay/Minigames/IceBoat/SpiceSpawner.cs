using System;
using System.Collections.Generic;
using UnityEngine;

namespace GamePlay.Minigames.IceBoat
{
    /// <summary>
    /// 素材（香辛料）の出現を担当する．
    /// 開始時にまとめて置き，その後は時間経過とともに出現間隔を短くしながら追加する．
    /// </summary>
    public class SpiceSpawner : MonoBehaviour
    {
        [Header("参照")]
        [SerializeField] private IceBoatField field;
        [SerializeField] private SpicePickup pickupPrefab;
        [Tooltip("自機．自機に重なる位置へは出現させない．")]
        [SerializeField] private IceBoatController boat;

        [Header("出現数")]
        [Tooltip("開始時に置く個数．")]
        [SerializeField] private int initialCount = 5;
        [Tooltip("フィールド上に同時に存在できる上限数．")]
        [SerializeField] private int maxActiveCount = 15;

        [Header("出現間隔（秒）")]
        [Tooltip("ゲーム開始直後の出現間隔．")]
        [SerializeField] private float startInterval = 1.0f;
        [Tooltip("ゲーム終了直前の出現間隔．開始から終了まで一定の割合で短くなる．")]
        [SerializeField] private float endInterval = 0.4f;

        [Header("出現位置")]
        [Tooltip("外周から内側へ空ける距離．")]
        [SerializeField] private float edgeMargin = 0.5f;
        [Tooltip("自機からこの距離以内には出現させない．")]
        [SerializeField] private float minDistanceFromBoat = 1.0f;
        [Tooltip("自機から離れた位置を探す試行回数．見つからなければ最後の候補に置く．")]
        [SerializeField] private int maxPositionAttempts = 10;

        private readonly List<SpicePickup> activePickups = new List<SpicePickup>();
        private bool isSpawning;
        private float spawnDuration;
        private float elapsedTime;
        private float timeSinceLastSpawn;

        /// <summary>素材が1個回収されたときに通知する．</summary>
        public event Action PickupCollected;

        private void Update()
        {
            if (!isSpawning)
            {
                return;
            }

            elapsedTime += Time.deltaTime;
            timeSinceLastSpawn += Time.deltaTime;

            if (timeSinceLastSpawn < GetCurrentInterval())
            {
                return;
            }

            // 上限に達している間は待ち，回収されて空きができたらすぐ出す．
            if (activePickups.Count >= maxActiveCount)
            {
                return;
            }

            SpawnOne();
            timeSinceLastSpawn = 0f;
        }

        /// <summary>
        /// 開始時の素材をまとめて置く．
        /// </summary>
        public void SpawnInitial()
        {
            int count = Mathf.Min(initialCount, maxActiveCount);
            for (int i = 0; i < count; i++)
            {
                SpawnOne();
            }
        }

        /// <summary>
        /// 時間経過による追加出現を開始する．
        /// </summary>
        /// <param name="duration">ゲーム本編の長さ（秒）．出現間隔を短くしていく基準に使う．</param>
        public void StartSpawning(float duration)
        {
            spawnDuration = Mathf.Max(0.01f, duration);
            elapsedTime = 0f;
            timeSinceLastSpawn = 0f;
            isSpawning = true;
        }

        /// <summary>
        /// 追加出現を止める．置かれている素材は残す．
        /// </summary>
        public void StopSpawning()
        {
            isSpawning = false;
        }

        /// <summary>
        /// 置かれている素材をすべて消す．もう一度遊ぶときの初期化に使う．
        /// </summary>
        public void ClearAll()
        {
            foreach (SpicePickup pickup in activePickups)
            {
                if (pickup != null)
                {
                    pickup.Collected -= HandlePickupCollected;
                    Destroy(pickup.gameObject);
                }
            }

            activePickups.Clear();
        }

        /// <summary>
        /// 経過時間に応じた現在の出現間隔を返す．
        /// </summary>
        private float GetCurrentInterval()
        {
            float progress = Mathf.Clamp01(elapsedTime / spawnDuration);
            return Mathf.Lerp(startInterval, endInterval, progress);
        }

        /// <summary>
        /// 素材を1個出現させる．
        /// </summary>
        private void SpawnOne()
        {
            Vector2 position = FindSpawnPosition();
            SpicePickup pickup = Instantiate(pickupPrefab, position, Quaternion.identity, transform);
            pickup.Collected += HandlePickupCollected;
            activePickups.Add(pickup);
        }

        /// <summary>
        /// 自機から離れた出現位置を探す．
        /// </summary>
        private Vector2 FindSpawnPosition()
        {
            Vector2 candidate = field.GetRandomPoint(edgeMargin);
            float minDistanceSqr = minDistanceFromBoat * minDistanceFromBoat;

            for (int i = 0; i < maxPositionAttempts; i++)
            {
                if (boat == null || (candidate - boat.Position).sqrMagnitude >= minDistanceSqr)
                {
                    return candidate;
                }

                candidate = field.GetRandomPoint(edgeMargin);
            }

            return candidate;
        }

        /// <summary>
        /// 素材が回収されたときの処理．
        /// </summary>
        private void HandlePickupCollected(SpicePickup pickup)
        {
            pickup.Collected -= HandlePickupCollected;
            activePickups.Remove(pickup);
            PickupCollected?.Invoke();
        }

        private void OnValidate()
        {
            initialCount = Mathf.Max(0, initialCount);
            maxActiveCount = Mathf.Max(1, maxActiveCount);
            startInterval = Mathf.Max(0.05f, startInterval);
            endInterval = Mathf.Max(0.05f, endInterval);
            edgeMargin = Mathf.Max(0f, edgeMargin);
            minDistanceFromBoat = Mathf.Max(0f, minDistanceFromBoat);
            maxPositionAttempts = Mathf.Max(1, maxPositionAttempts);
        }
    }
}
