
using UnityEngine;

public class FishController : MonoBehaviour
{
    [Header("初期位置")]
    [SerializeField] private float initialY = -120f;

    [Header("ゆっくり移動")]
    [SerializeField] private float slowMinSpeed = 100f;
    [SerializeField] private float slowMaxSpeed = 250f;

    [Header("通常移動")]
    [SerializeField] private float normalMinSpeed = 350f;
    [SerializeField] private float normalMaxSpeed = 550f;

    [Header("高速移動")]
    [SerializeField] private float fastMinSpeed = 650f;
    [SerializeField] private float fastMaxSpeed = 850f;

    [Header("加速度")]
    [SerializeField] private float acceleration = 1300f;

    [Header("移動パターンの継続時間")]
    [SerializeField] private float minMoveTime = 0.6f;
    [SerializeField] private float maxMoveTime = 1.6f;

    [Header("停止設定")]
    [Range(0f, 1f)]
    [SerializeField] private float stopProbability = 0.15f;

    [SerializeField] private float minStopTime = 0.2f;
    [SerializeField] private float maxStopTime = 0.7f;

    private RectTransform fish;
    private RectTransform fishingArea;

    private float currentVelocity;
    private float targetVelocity;
    private float stateTimer;

    private bool isStopping;

    private void Awake()
    {
        fish = GetComponent<RectTransform>();

        fishingArea =
            transform.parent.GetComponent<RectTransform>();
    }

    private void OnEnable()
    {
        float maxY = GetMoveLimit();

        // 初期位置を設定
        fish.anchoredPosition = new Vector2(
            0f,
            Mathf.Clamp(initialY, -maxY, maxY)
        );

        currentVelocity = 0f;

        // ゲーム開始時は停止せずに移動
        ChangeMovement(false);
    }

    private void Update()
    {
        float deltaTime = Time.deltaTime;

        Vector2 position = fish.anchoredPosition;

        float maxY = GetMoveLimit();

        // 停止中は完全に止まってから時間を計測
        if (!isStopping ||
            Mathf.Abs(currentVelocity) < 0.01f)
        {
            stateTimer -= deltaTime;
        }

        // 移動パターンを変更
        if (stateTimer <= 0f)
        {
            ChangeMovement(true);
        }

        // 上端・下端付近で方向転換
        if (!isStopping)
        {
            if (position.y >= maxY - 1f &&
                targetVelocity > 0f)
            {
                targetVelocity = -targetVelocity;
            }
            else if (position.y <= -maxY + 1f &&
                     targetVelocity < 0f)
            {
                targetVelocity = -targetVelocity;
            }
        }

        // 枠の端に近づいたら減速
        float distanceToEdge = targetVelocity > 0f
            ? maxY - position.y
            : maxY + position.y;

        float safeSpeed = Mathf.Sqrt(
            2f * acceleration *
            Mathf.Max(0f, distanceToEdge)
        );

        float desiredVelocity = Mathf.Clamp(
            targetVelocity,
            -safeSpeed,
            safeSpeed
        );

        // 目標速度に向かって徐々に加速・減速
        currentVelocity = Mathf.MoveTowards(
            currentVelocity,
            desiredVelocity,
            acceleration * deltaTime
        );

        // 移動後の位置を計算
        float nextY =
            position.y + currentVelocity * deltaTime;

        // 大きな枠からはみ出さないように制限
        position.y = Mathf.Clamp(nextY, -maxY, maxY);

        // 枠の端に到達した場合は速度をリセット
        if (nextY != position.y)
        {
            currentVelocity = 0f;
        }

        fish.anchoredPosition = position;
    }

    private void ChangeMovement(bool allowStop)
    {
        // 一定確率で停止する
        if (allowStop &&
            Random.value < stopProbability)
        {
            isStopping = true;

            targetVelocity = 0f;

            stateTimer = Random.Range(
                minStopTime,
                maxStopTime
            );

            return;
        }

        isStopping = false;

        float randomValue = Random.value;

        float speed;

        // 移動速度をランダムに選択
        if (randomValue < 0.25f)
        {
            // ゆっくり移動
            speed = Random.Range(
                slowMinSpeed,
                slowMaxSpeed
            );
        }
        else if (randomValue < 0.60f)
        {
            // 通常移動
            speed = Random.Range(
                normalMinSpeed,
                normalMaxSpeed
            );
        }
        else
        {
            // 高速移動
            speed = Random.Range(
                fastMinSpeed,
                fastMaxSpeed
            );
        }

        // 上昇・下降をランダムに決定
        float direction =
            Random.value < 0.5f ? -1f : 1f;

        targetVelocity = speed * direction;

        // 現在の移動パターンを続ける時間
        stateTimer = Random.Range(
            minMoveTime,
            maxMoveTime
        );
    }

    private float GetMoveLimit()
    {
        return Mathf.Max(
            0f,
            (fishingArea.rect.height -
             fish.rect.height) / 2f
        );
    }
}
