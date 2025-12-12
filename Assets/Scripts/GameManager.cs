using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager I;

    [Header("UI")]
    public TMP_Text scoreText;
    public TMP_Text livesText;

    [Header("Game Over UI")]
    public GameObject gameOverPanel;
    public TMP_Text finalScoreText;

    public int startingLives = 3;

    private int score;
    private int lives;
    private bool isGameOver;

    private void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;
    }

    private void Start()
    {
        lives = startingLives;
        score = 0;
        isGameOver = false;

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        RefreshUI();
    }

    public void AddScore(int amount)
    {
        if (isGameOver) return;
        score += amount;
        RefreshUI();
    }

    public void AddLife(int amount)
    {
        if (isGameOver) return;
        lives += amount;
        if (lives < 0) lives = 0;
        RefreshUI();
    }

    public void LoseLife()
    {
        if (isGameOver) return;

        lives--;
        if (lives <= 0)
        {
            lives = 0;
            GameOver();
        }
        RefreshUI();
    }

    private void RefreshUI()
    {
        if (scoreText != null) scoreText.text = "Score: " + score;
        if (livesText != null) livesText.text = "Lives: " + lives;
    }

    private void GameOver()
    {
        isGameOver = true;

        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        if (finalScoreText != null) finalScoreText.text = "Final Score: " + score;

        Time.timeScale = 0f;
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Game");
    }

    public void ExitToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("StartMenu");
    }

    public bool IsGameOver()
    {
        return isGameOver;
    }
}
