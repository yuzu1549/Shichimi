
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class FishingBarController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 400f;

    private RectTransform playerBar;
    private RectTransform fishingArea;

    private void Awake()
    {
        playerBar = GetComponent<RectTransform>();
        fishingArea = transform.parent.GetComponent<RectTransform>();
    }

    private void OnEnable()
    {
        // 初期位置を一番下に設定
        float minY = -(fishingArea.rect.height
                       - playerBar.rect.height) / 2f;

        playerBar.anchoredPosition = new Vector2(0f, minY);
    }

    private void Update()
    {
        Vector2 position = playerBar.anchoredPosition;

        // Enterキーを押している時は上昇
        if (IsEnterPressed())
        {
            position.y += moveSpeed * Time.deltaTime;
        }
        // Enterキーを押していない時は下降
        else
        {
            position.y -= moveSpeed * Time.deltaTime;
        }

        // 移動範囲の上限と下限を計算
        float maxY = (fishingArea.rect.height
                      - playerBar.rect.height) / 2f;

        float minY = -maxY;

        // 大きな枠からはみ出さないように制限
        position.y = Mathf.Clamp(position.y, minY, maxY);

        playerBar.anchoredPosition = position;
    }

    private bool IsEnterPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null &&
               (Keyboard.current.enterKey.isPressed ||
                Keyboard.current.numpadEnterKey.isPressed);
#else
        return Input.GetKey(KeyCode.Return) ||
               Input.GetKey(KeyCode.KeypadEnter);
#endif
    }
}
