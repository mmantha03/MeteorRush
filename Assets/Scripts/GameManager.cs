using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int playerHealth = 3;
    public GameObject[] healthIcons;

    public int score = 0;
    public TextMeshProUGUI scoreText;

    public GameObject gameOverPanel;

    public AudioSource audioSource;
    public AudioClip enemyExplosionClip;
    public AudioClip playerLoseClip;

    private bool gameOver = false;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f;
        gameOver = false;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        UpdateHealthUI();
        UpdateScoreUI();
    }

    public void AddScore(int amount)
    {
        if (gameOver) return;

        score += amount;
        UpdateScoreUI();
    }

    public void PlayerHit()
    {
        if (gameOver) return;

        playerHealth--;
        UpdateHealthUI();

        if (playerHealth <= 0)
        {
            PlayerLose();
        }
    }

    public void PlayerLose()
    {
        if (gameOver) return;

        gameOver = true;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        else
        {
            Debug.LogWarning("GameOverPanel is not connected to GameManager.");
        }

        if (audioSource != null && playerLoseClip != null)
        {
            audioSource.PlayOneShot(playerLoseClip);
        }

        Invoke(nameof(RestartGame), 2.5f);
    }

    public void EnemyDestroyed()
    {
        if (gameOver) return;

        if (audioSource != null && enemyExplosionClip != null)
        {
            audioSource.PlayOneShot(enemyExplosionClip);
        }

        AddScore(100);
    }

    void UpdateHealthUI()
    {
        for (int i = 0; i < healthIcons.Length; i++)
        {
            healthIcons[i].SetActive(i < playerHealth);
        }
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}