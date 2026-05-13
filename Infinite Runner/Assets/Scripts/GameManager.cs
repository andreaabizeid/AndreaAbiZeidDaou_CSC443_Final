using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private GameConfig config;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;

    public float ScrollSpeed { get; private set; }
    public float Distance { get; private set; }

    public bool IsGameOver = false;

    private int highScore;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }

        Instance = this;
        ScrollSpeed = config.startSpeed;

        highScore = PlayerPrefs.GetInt("HighScore", 0);
    }

    void Update()
    {
        if (IsGameOver)
            return;

        ScrollSpeed = Mathf.Min(ScrollSpeed + config.speedIncreaseRate * Time.deltaTime, config.maxSpeed);
        Distance += ScrollSpeed * Time.deltaTime;

        int currentScore = Mathf.FloorToInt(Distance / 10f);
        scoreText.text = "Score: " + currentScore;

        if (currentScore > highScore)
        {
            highScore = currentScore;
            PlayerPrefs.SetInt("HighScore", highScore);
        }
    }

    public void ShowHighScore()
    {
        highScoreText.text = "High Score: " + highScore;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}