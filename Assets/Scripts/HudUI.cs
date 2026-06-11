using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Top-center HUD: level label, EXP bar (yellow, RGB flash on level-up), survival timer.
/// </summary>
public class HudUI : MonoBehaviour
{
    [SerializeField] private Text levelText;
    [SerializeField] private Text timerText;
    [SerializeField] private Image expBarFill;
    [SerializeField] private Image expBarBg;

    private PlayerLevel playerLevel;
    private GameManager gameManager;

    // RGB flash state
    private bool isFlashing;
    private float flashTimer;
    private const float FlashDuration = 2.5f;
    private static readonly Color DefaultBarColor = new Color(1f, 0.85f, 0f); // yellow

    void Start()
    {
        playerLevel = FindObjectOfType<PlayerLevel>();
        gameManager = FindObjectOfType<GameManager>();

        if (playerLevel != null)
            playerLevel.OnLevelUp += OnLevelUp;
    }

    void OnDestroy()
    {
        if (playerLevel != null)
            playerLevel.OnLevelUp -= OnLevelUp;
    }

    void OnLevelUp(int level)
    {
        isFlashing = true;
        flashTimer = FlashDuration;
    }

    void Update()
    {
        if (playerLevel == null) return;

        // Level text
        if (levelText != null)
            levelText.text = $"Lv.{playerLevel.level}";

        // EXP bar fill
        if (expBarFill != null)
        {
            float pct = playerLevel.expToNextLevel > 0f
                ? playerLevel.currentExp / playerLevel.expToNextLevel
                : 0f;
            expBarFill.fillAmount = pct;
        }

        // Survival timer (use unscaled so it still ticks during level-up pause)
        if (timerText != null)
        {
            float t = Time.realtimeSinceStartup; // raw uptime
            // Use GameManager survival time if available
            timerText.text = FormatTime(GetSurvivalTime());
        }

        // RGB flash
        if (isFlashing)
        {
            flashTimer -= Time.unscaledDeltaTime;
            float hue = Mathf.Repeat(Time.realtimeSinceStartup * 2f, 1f);
            Color rgb = Color.HSVToRGB(hue, 1f, 1f);
            if (expBarFill != null) expBarFill.color = rgb;
            if (flashTimer <= 0f)
            {
                isFlashing = false;
                if (expBarFill != null) expBarFill.color = DefaultBarColor;
            }
        }
    }

    float GetSurvivalTime()
    {
        // Read the private survivalTime via GameManager public property
        if (gameManager != null) return gameManager.SurvivalTime;
        return Time.timeSinceLevelLoad;
    }

    static string FormatTime(float t)
    {
        int m = Mathf.FloorToInt(t / 60f);
        int s = Mathf.FloorToInt(t % 60f);
        return $"{m:00}:{s:00}";
    }

    public void Setup(Text level, Text timer, Image fill, Image bg)
    {
        levelText = level;
        timerText = timer;
        expBarFill = fill;
        expBarBg = bg;
    }
}
