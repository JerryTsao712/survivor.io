using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelUpManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject levelUpPanel;
    public Button[] optionButtons;
    public Text[] optionTitles;
    public Text[] optionDescs;

    [Header("All Available Upgrades")]
    public UpgradeData[] allUpgrades;

    public bool IsPanelOpen => levelUpPanel != null && levelUpPanel.activeSelf;

    private PlayerLevel playerLevel;
    private PlayerController playerController;
    private AutoShooter autoShooter;
    private Bullet bulletTemplate;

    private UpgradeData[] currentChoices = new UpgradeData[3];

    void Start()
    {
        playerLevel = FindObjectOfType<PlayerLevel>();
        playerController = FindObjectOfType<PlayerController>();
        autoShooter = FindObjectOfType<AutoShooter>();

        if (playerLevel != null)
            playerLevel.OnLevelUp += HandleLevelUp;

        if (levelUpPanel != null)
            levelUpPanel.SetActive(false);

        for (int i = 0; i < optionButtons.Length; i++)
        {
            int idx = i;
            optionButtons[i].onClick.AddListener(() => ChooseUpgrade(idx));
        }
    }

    void OnDestroy()
    {
        if (playerLevel != null)
            playerLevel.OnLevelUp -= HandleLevelUp;
    }

    void HandleLevelUp(int newLevel)
    {
        ShowPanel();
    }

    void ShowPanel()
    {
        List<UpgradeData> pool = new List<UpgradeData>(allUpgrades);
        for (int i = 0; i < 3 && pool.Count > 0; i++)
        {
            int r = Random.Range(0, pool.Count);
            currentChoices[i] = pool[r];
            pool.RemoveAt(r);

            if (i < optionTitles.Length)
                optionTitles[i].text = currentChoices[i].upgradeName;
            if (i < optionDescs.Length)
                optionDescs[i].text = currentChoices[i].description;
            if (i < optionButtons.Length)
                optionButtons[i].gameObject.SetActive(true);
        }

        levelUpPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    void ChooseUpgrade(int index)
    {
        if (index >= currentChoices.Length || currentChoices[index] == null) return;

        ApplyUpgrade(currentChoices[index]);

        levelUpPanel.SetActive(false);
        Time.timeScale = 1f;

        HudUI hud = FindObjectOfType<HudUI>();
        if (hud != null) hud.StopFlash();
    }

void ApplyUpgrade(UpgradeData data)
    {
        switch (data.upgradeType)
        {
            case UpgradeType.AttackDamage:
                if (autoShooter != null)
                    autoShooter.damage += data.value;
                break;

            case UpgradeType.AttackSpeed:
                if (autoShooter != null)
                {
                    float currentAPS = autoShooter.fireInterval > 0f ? 1f / autoShooter.fireInterval : 0f;
                    float newAPS = currentAPS + data.value;
                    autoShooter.fireInterval = newAPS > 0f ? 1f / newAPS : autoShooter.fireInterval;
                }
                break;

            case UpgradeType.MoveSpeed:
                if (playerController != null)
                    playerController.moveSpeed += data.value;
                break;

            case UpgradeType.MaxHealth:
                if (playerController != null)
                    playerController.IncreaseMaxHealth(data.value);
                break;
        }

        Debug.Log($"[LevelUp] Applied: {data.upgradeName} | dmg={autoShooter?.damage:F1} interval={autoShooter?.fireInterval:F3} spd={playerController?.moveSpeed:F1} maxHp={playerController?.maxHealth:F1}");
    }
}
