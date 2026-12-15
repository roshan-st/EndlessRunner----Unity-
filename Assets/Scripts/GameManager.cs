using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public bool gameOver = false;

    public GameObject gameOverPanel;
    public TMP_Text finalScoreText;
    public TMP_Text finalCoinsText;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    public void GameOver()
    {
        if (gameOver)
            return;

        gameOver = true;

        // Show the panel
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        // Fill in final score
        if (finalScoreText != null)
            finalScoreText.text =
                "SCORE  " + ScoreManager.Instance.GetScore();

        // Fill in final coins
        if (finalCoinsText != null)
            finalCoinsText.text =
                "COINS  " + CoinManager.Instance.GetCoins();

        // Freeze the game
        Time.timeScale = 0f;

        Debug.Log("GAME OVER");
    }
}