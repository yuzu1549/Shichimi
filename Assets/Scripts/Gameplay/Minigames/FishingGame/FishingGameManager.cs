
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FishingGameManager : MonoBehaviour
{
    [SerializeField] private Button startButton;
    [SerializeField] private TMP_Text countdownText;
    [SerializeField] private GameObject fishingArea;

    private bool isPlaying = false;
    private bool isCountingDown = false;

    private void Start()
    {
        startButton.gameObject.SetActive(true);
        countdownText.gameObject.SetActive(false);

        // ゲーム開始前は枠を非表示
        fishingArea.SetActive(false);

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

        for (int i = 3; i > 0; i--)
        {
            countdownText.text = i.ToString();

            yield return new WaitForSeconds(1f);
        }

        countdownText.text = "START!";

        yield return new WaitForSeconds(1f);

        countdownText.gameObject.SetActive(false);

        isCountingDown = false;

        StartGame();
    }

    private void StartGame()
    {
        isPlaying = true;

        // 魚釣りの枠を表示
        fishingArea.SetActive(true);

        Debug.Log("魚釣りゲーム開始！");
    }
}
