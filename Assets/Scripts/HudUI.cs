using UnityEngine;
using UnityEngine.UI;

public class HudUI : MonoBehaviour
{
    [SerializeField] private Text levelText;
    [SerializeField] private Text timerText;
    [SerializeField] private Image expBarFill;
    [SerializeField] private Image expBarBg;
    [SerializeField] private Text expLabel;   // shows "80/100"

    private PlayerLevel playerLevel;
    private GameManager gameManager;

    private bool isFlashing;
    private static readonly Color DefaultBarColor = new Color(1f, 0.85f, 0f);
    private static readonly Color BgColor         = Color.black;

    void Start()
    {
        playerLevel = FindObjectOfType<PlayerLevel>();
        gameManager = FindObjectOfType<GameManager>();

        if (playerLevel != null)
            playerLevel.OnLevelUp += OnLevelUp;

        // enforce colors
        if (expBarBg   != null) expBarBg.color   = BgColor;
        if (expBarFill != null) expBarFill.color  = DefaultBarColor;
    }

    void OnDestroy()
    {
        if (playerLevel != null)
            playerLevel.OnLevelUp -= OnLevelUp;
    }

    void OnLevelUp(int level)
    {
        isFlashing = true;
    }

    /// <summary>Called by LevelUpManager when the player closes the upgrade panel.</summary>
    public void StopFlash()
    {
        isFlashing = false;
        if (expBarFill != null) expBarFill.color = DefaultBarColor;
    }

    void Update()
    {
        if (playerLevel == null) return;

        // Level
        if (levelText != null)
            levelText.text = "Lv." + playerLevel.level;

        // EXP bar + label
        float cur  = playerLevel.currentExp;
        float next = playerLevel.expToNextLevel;
        float pct  = next > 0f ? cur / next : 0f;

        if (expBarFill != null)
            expBarFill.fillAmount = pct;

        if (expLabel != null)
            expLabel.text = Mathf.FloorToInt(cur) + " / " + Mathf.FloorToInt(next);

        // Timer
        if (timerText != null)
            timerText.text = FormatTime(GetSurvivalTime());

        // RGB flash — continues until StopFlash() called
        if (isFlashing && expBarFill != null)
        {
            float hue = Mathf.Repeat(Time.realtimeSinceStartup * 2f, 1f);
            expBarFill.color = Color.HSVToRGB(hue, 1f, 1f);
        }
    }

    float GetSurvivalTime()
    {
        if (gameManager != null) return gameManager.SurvivalTime;
        return Time.timeSinceLevelLoad;
    }

    static string FormatTime(float t)
    {
        int m = Mathf.FloorToInt(t / 60f);
        int s = Mathf.FloorToInt(t % 60f);
        return string.Format("{0:00}:{1:00}", m, s);
    }

    public void Setup(Text level, Text timer, Image fill, Image bg, Text label)
    {
        levelText  = level;
        timerText  = timer;
        expBarFill = fill;
        expBarBg   = bg;
        expLabel   = label;
    }
}
