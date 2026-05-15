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

    [Header("Powerups")]
    [SerializeField] private float doubleScoreDuration = 7f;

    public float ScrollSpeed { get; private set; }
    public float Distance { get; private set; }

    public bool IsGameOver = false;

    private int highScore;
    private int coins = 0;
    private bool isPaused = false;

    private bool doubleScoreActive = false;
    private float doubleScoreTimer = 0f;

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

    void Start()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayGameplayMusic();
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

        if (doubleScoreActive)
        {
            doubleScoreTimer -= Time.deltaTime;

            if (doubleScoreTimer <= 0f)
                doubleScoreActive = false;
        }

        float scoreMultiplier = doubleScoreActive ? 2f : 1f;
        Distance += ScrollSpeed * Time.deltaTime * scoreMultiplier;

        int currentScore = Mathf.FloorToInt(Distance / 5f);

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

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayCoinPickup();
    }

    public void ActivateDoubleScore()
    {
        doubleScoreActive = true;
        doubleScoreTimer = doubleScoreDuration;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayDoubleScorePickup();
    }

    public void GameOver()
    {
        if (IsGameOver)
            return;

        IsGameOver = true;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayDeath();
    }

    public void ShowHighScore()
    {
        highScoreText.text = "High Score: " + highScore;
    }

    public void RestartGame()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayButtonClick();

        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayButtonClick();

        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void TogglePause()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayButtonClick();

        isPaused = !isPaused;
        pausePanel.SetActive(isPaused);
        Time.timeScale = isPaused ? 0f : 1f;
    }
}