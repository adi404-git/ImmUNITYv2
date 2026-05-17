using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI scoreText;
    public GameObject gameOverPanel;
    public TextMeshProUGUI finalScoreText;

    private float scoreCount = 0f;
    private bool isGameActive = true;

    // Throttle UI text updates — no need to set string every single frame
    private float uiUpdateTimer = 0f;
    private const float UI_UPDATE_INTERVAL = 0.1f; // 10 times per second is plenty

    void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        scoreCount = 0f;
    }

    void Update()
    {
        if (!isGameActive || Time.timeScale <= 0f)
            return;

        scoreCount += Time.deltaTime * 60f; // 60 pts/sec, same feel as before (was += 1 per frame at ~60fps)

        uiUpdateTimer += Time.deltaTime;
        if (uiUpdateTimer >= UI_UPDATE_INTERVAL)
        {
            uiUpdateTimer = 0f;
            if (scoreText != null)
                scoreText.text = scoreCount.ToString("0");
        }
    }

    public void GameOver()
    {
        isGameActive = false;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            if (finalScoreText != null)
                finalScoreText.text = "Final Score: " + scoreCount.ToString("0");
        }
    }
}