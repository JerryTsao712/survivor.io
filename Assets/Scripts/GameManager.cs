using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private GameObject deathPanel;
    [SerializeField] private Text timeText;
    [SerializeField] private Text highScoreText;
    [SerializeField] private Text restartHintText;
    [SerializeField] private Button restartButton;

    private float survivalTime;
    public float SurvivalTime => survivalTime;
    private bool isDead;
    public bool IsDead => isDead;

    const string HighScoreKey = "HighScore";

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        if (restartButton != null)
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(Restart);
        }
        if (restartHintText != null)
            restartHintText.text = "Press R to restart";
        if (deathPanel != null)
            deathPanel.SetActive(false);
    }

    void Update()
    {
        if (!isDead)
            survivalTime += Time.deltaTime;
    }

    public void OnPlayerDead()
    {
        if (isDead) return;
        isDead = true;
        Time.timeScale = 0f;

        float best = PlayerPrefs.GetFloat(HighScoreKey, 0f);
        if (survivalTime > best)
        {
            best = survivalTime;
            PlayerPrefs.SetFloat(HighScoreKey, best);
            PlayerPrefs.Save();
        }

        if (timeText != null)
            timeText.text = $"Survived: {FormatTime(survivalTime)}";
        if (highScoreText != null)
            highScoreText.text = $"Highest Score: {FormatTime(best)}";
        if (restartHintText != null)
            restartHintText.text = "Press R to restart";
        if (deathPanel != null)
            deathPanel.SetActive(true);
    }

public void Restart()
    {
        Time.timeScale = 1f;
        EnemyCounter.Reset();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    static string FormatTime(float t)
    {
        int m = Mathf.FloorToInt(t / 60f);
        int s = Mathf.FloorToInt(t % 60f);
        return $"{m:00}:{s:00}";
    }

    public void Setup(GameObject panel, Text survived, Text highScore, Button restart, Text restartHint = null)
    {
        deathPanel = panel;
        timeText = survived;
        highScoreText = highScore;
        restartButton = restart;
        restartHintText = restartHint;
        deathPanel.SetActive(false);
    }
}
