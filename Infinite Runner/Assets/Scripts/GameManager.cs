using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private GameConfig config;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI coinText;
    [SerializeField] private TextMeshProUGUI highScoreText;
    [SerializeField] private GameObject pausePanel;

    public float ScrollSpeed { get; private set; }
    public float Distance { get; private set; }

    public bool IsGameOver = false;

    private int highScore;
    private int coins = 0;
    private bool isPaused = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        ScrollSpeed = config.startSpeed;

        highScore = PlayerPrefs.GetInt("HighScore", 0);
    }

    void Update()
    {
        if (!IsGameOver &&
            Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            TogglePause();
        }

        if (IsGameOver || isPaused)
            return;

        ScrollSpeed = Mathf.Min(
            ScrollSpeed + config.speedIncreaseRate * Time.deltaTime,
            config.maxSpeed);

        Distance += ScrollSpeed * Time.deltaTime;

        int currentScore = Mathf.FloorToInt(Distance / 10f);
        scoreText.text = "Score: " + currentScore;
        coinText.text = "Coins: " + coins;

        if (currentScore > highScore)
        {
            highScore = currentScore;
            PlayerPrefs.SetInt("HighScore", highScore);
        }
    }

    public void AddCoin()
    {
        coins++;
        coinText.text = "Coins: " + coins;
    }

    public void ShowHighScore()
    {
        highScoreText.text = "High Score: " + highScore;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        pausePanel.SetActive(isPaused);

        Time.timeScale = isPaused ? 0f : 1f;
    }
}