
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FishingGameManager : MonoBehaviour
{
    [SerializeField] private Button startButton;
    [SerializeField] private TMP_Text countdownText;

    private bool isPlaying = false;
    private bool isCountingDown = false;

    private void Start()
    {
        startButton.gameObject.SetActive(true);
        countdownText.gameObject.SetActive(false);

        startButton.onClick.AddListener(OnStartButton);
    }

    private void OnStartButton()
    {
        if (isPlaying || isCountingDown)
        {
            return;
        }

        StartCoroutine(Countdown());
    }

    private IEnumerator Countdown()
    {
        isCountingDown = true;

        startButton.gameObject.SetActive(false);
        countdownText.gameObject.SetActive(true);

        // 3秒間のカウントダウン
        for (int i = 3; i > 0; i--)
        {
            countdownText.text = i.ToString();

            yield return new WaitForSeconds(1f);
        }

        // ゲーム開始の表示
        countdownText.text = "START!";

        yield return new WaitForSeconds(1f);

        countdownText.gameObject.SetActive(false);

        isCountingDown = false;

        StartGame();
    }

    private void StartGame()
    {
        isPlaying = true;

        Debug.Log("魚釣りゲーム開始！");
    }
}
