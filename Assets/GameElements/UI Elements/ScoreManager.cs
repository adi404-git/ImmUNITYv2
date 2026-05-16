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

    void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
            
        scoreCount = 0;
    }

    void Update()
    {
        
        if (isGameActive && Time.timeScale > 0) 
        {
            scoreCount += 1; 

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
            finalScoreText.text = "Final Score: " + scoreCount.ToString("0");
        }
    }
}