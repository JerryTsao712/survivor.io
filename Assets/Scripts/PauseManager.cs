using UnityEngine;
using UnityEngine.UI;

public class PauseManager : MonoBehaviour
{
    public static PauseManager Instance { get; private set; }

    [Header("UI References")]
    public GameObject pausePanel;
    public Text pauseTimeText;
    public Text pauseHighScoreText;
    public Text pauseStatsText;

    private bool isPaused;
    public bool IsPaused => isPaused;

    private GameManager gameManager;
    private LevelUpManager levelUpManager;
    private PlayerController playerController;
    private AutoShooter autoShooter;

    const string HighScoreKey = "HighScore";

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        gameManager      = FindObjectOfType<GameManager>();
        levelUpManager   = FindObjectOfType<LevelUpManager>();
        playerController = FindObjectOfType<PlayerController>();
        autoShooter      = FindObjectOfType<AutoShooter>();

        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            TogglePause();

        if (Input.GetKeyDown(KeyCode.R) && gameManager != null && gameManager.IsDead)
            gameManager.Restart();

        if (isPaused)
            UpdateStatsText();
    }

    public void TogglePause()
    {
        if (gameManager != null && gameManager.IsDead) return;
        if (levelUpManager != null && levelUpManager.IsPanelOpen) return;

        if (isPaused) Resume();
        else Pause();
    }

    void Pause()
    {
        isPaused = true;
        Time.timeScale = 0f;

        float survived = gameManager != null ? gameManager.SurvivalTime : Time.timeSinceLevelLoad;
        float best = PlayerPrefs.GetFloat(HighScoreKey, 0f);
        if (survived > best) best = survived;

        if (pauseTimeText != null)
            pauseTimeText.text = $"Survived: {FormatTime(survived)}";
        if (pauseHighScoreText != null)
            pauseHighScoreText.text = $"Highest Score: {FormatTime(best)}";

        UpdateStatsText();

        if (pausePanel != null)
            pausePanel.SetActive(true);
    }

    void UpdateStatsText()
    {
        if (pauseStatsText == null) return;

        float moveSpeed = playerController != null ? playerController.moveSpeed : 0f;
        float attackSpeed = autoShooter != null && autoShooter.fireInterval > 0f ? 1f / autoShooter.fireInterval : 0f;
        float damage = autoShooter != null ? autoShooter.damage : 0f;
        float curHp = playerController != null ? playerController.currentHealth : 0f;
        float maxHp = playerController != null ? playerController.maxHealth : 0f;

        pauseStatsText.text =
            $"Move Speed: {moveSpeed:F1}\n" +
            $"Attack Speed: {attackSpeed:F1}/s\n" +
            $"Attack Damage: {damage:F1}\n" +
            $"Health: {Mathf.CeilToInt(curHp)} / {Mathf.CeilToInt(maxHp)}";
    }

    void Resume()
    {
        isPaused = false;
        Time.timeScale = 1f;
        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    static string FormatTime(float t)
    {
        int m = Mathf.FloorToInt(t / 60f);
        int s = Mathf.FloorToInt(t % 60f);
        return $"{m:00}:{s:00}";
    }

    public void Setup(GameObject panel, Text timeText, Text highScoreText, Text statsText = null)
    {
        pausePanel         = panel;
        pauseTimeText      = timeText;
        pauseHighScoreText = highScoreText;
        pauseStatsText     = statsText;
        pausePanel.SetActive(false);
    }
}
