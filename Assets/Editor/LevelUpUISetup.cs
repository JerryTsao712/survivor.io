using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

/// <summary>
/// Editor utility: creates the Level Up Panel UI structure in the scene.
/// Run via menu: Survivor -> Setup Level Up UI
/// </summary>
public class LevelUpUISetup : Editor
{
    [MenuItem("Survivor/Setup Level Up UI")]
    public static void CreateLevelUpUI()
    {
        // ---- Canvas ----
        Canvas existingCanvas = Object.FindObjectOfType<Canvas>();
        GameObject canvasGO;
        if (existingCanvas != null)
        {
            canvasGO = existingCanvas.gameObject;
        }
        else
        {
            canvasGO = new GameObject("Canvas");
            Canvas canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGO.AddComponent<CanvasScaler>();
            canvasGO.AddComponent<GraphicRaycaster>();
        }

        // ---- LevelUpManager GameObject ----
        GameObject managerGO = new GameObject("LevelUpManager");
        LevelUpManager mgr = managerGO.AddComponent<LevelUpManager>();

        // ---- Overlay (dim background) ----
        GameObject overlay = new GameObject("LevelUpPanel");
        overlay.transform.SetParent(canvasGO.transform, false);
        Image overlayImg = overlay.AddComponent<Image>();
        overlayImg.color = new Color(0f, 0f, 0f, 0.6f);
        RectTransform overlayRect = overlay.GetComponent<RectTransform>();
        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.offsetMin = Vector2.zero;
        overlayRect.offsetMax = Vector2.zero;

        // ---- Title ----
        GameObject titleGO = new GameObject("TitleText");
        titleGO.transform.SetParent(overlay.transform, false);
        Text titleText = titleGO.AddComponent<Text>();
        titleText.text = "LEVEL UP!";
        titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        titleText.fontSize = 48;
        titleText.fontStyle = FontStyle.Bold;
        titleText.alignment = TextAnchor.MiddleCenter;
        titleText.color = Color.yellow;
        RectTransform titleRect = titleGO.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 0.75f);
        titleRect.anchorMax = new Vector2(0.5f, 0.9f);
        titleRect.sizeDelta = new Vector2(400f, 80f);
        titleRect.anchoredPosition = Vector2.zero;

        // ---- 3 Option Buttons ----
        Button[] buttons = new Button[3];
        Text[] titles = new Text[3];
        Text[] descs = new Text[3];

        float[] xPositions = { -320f, 0f, 320f };

        for (int i = 0; i < 3; i++)
        {
            GameObject btnGO = new GameObject($"UpgradeButton_{i}");
            btnGO.transform.SetParent(overlay.transform, false);

            Image btnImg = btnGO.AddComponent<Image>();
            btnImg.color = new Color(0.15f, 0.15f, 0.3f, 1f);
            buttons[i] = btnGO.AddComponent<Button>();

            ColorBlock cb = buttons[i].colors;
            cb.normalColor = new Color(0.15f, 0.15f, 0.3f, 1f);
            cb.highlightedColor = new Color(0.3f, 0.3f, 0.6f, 1f);
            cb.pressedColor = new Color(0.1f, 0.1f, 0.2f, 1f);
            buttons[i].colors = cb;

            RectTransform btnRect = btnGO.GetComponent<RectTransform>();
            btnRect.anchorMin = new Vector2(0.5f, 0.35f);
            btnRect.anchorMax = new Vector2(0.5f, 0.65f);
            btnRect.sizeDelta = new Vector2(260f, 200f);
            btnRect.anchoredPosition = new Vector2(xPositions[i], 0f);

            // Title label
            GameObject titleLabelGO = new GameObject("Title");
            titleLabelGO.transform.SetParent(btnGO.transform, false);
            titles[i] = titleLabelGO.AddComponent<Text>();
            titles[i].font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            titles[i].fontSize = 22;
            titles[i].fontStyle = FontStyle.Bold;
            titles[i].alignment = TextAnchor.UpperCenter;
            titles[i].color = Color.white;
            titles[i].text = $"Upgrade {i + 1}";
            RectTransform tRect = titleLabelGO.GetComponent<RectTransform>();
            tRect.anchorMin = new Vector2(0f, 0.6f);
            tRect.anchorMax = Vector2.one;
            tRect.offsetMin = new Vector2(8f, 0f);
            tRect.offsetMax = new Vector2(-8f, -8f);

            // Description label
            GameObject descLabelGO = new GameObject("Desc");
            descLabelGO.transform.SetParent(btnGO.transform, false);
            descs[i] = descLabelGO.AddComponent<Text>();
            descs[i].font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            descs[i].fontSize = 16;
            descs[i].alignment = TextAnchor.MiddleCenter;
            descs[i].color = new Color(0.85f, 0.85f, 0.85f);
            descs[i].text = "Description";
            RectTransform dRect = descLabelGO.GetComponent<RectTransform>();
            dRect.anchorMin = Vector2.zero;
            dRect.anchorMax = new Vector2(1f, 0.6f);
            dRect.offsetMin = new Vector2(8f, 8f);
            dRect.offsetMax = new Vector2(-8f, 0f);
        }

        // ---- Wire up LevelUpManager ----
        mgr.levelUpPanel = overlay;
        mgr.optionButtons = buttons;
        mgr.optionTitles = titles;
        mgr.optionDescs = descs;

        // Deactivate panel by default
        overlay.SetActive(false);

        // ---- Create ScriptableObject assets ----
        CreateUpgradeAssets(mgr);

        // Mark scene dirty
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log("[LevelUpUISetup] Level Up UI created successfully! Check LevelUpManager in the scene.");
        Selection.activeGameObject = managerGO;
    }

    static void CreateUpgradeAssets(LevelUpManager mgr)
    {
        string folder = "Assets/ScriptableObjects/Upgrades";
        if (!AssetDatabase.IsValidFolder("Assets/ScriptableObjects"))
            AssetDatabase.CreateFolder("Assets", "ScriptableObjects");
        if (!AssetDatabase.IsValidFolder(folder))
            AssetDatabase.CreateFolder("Assets/ScriptableObjects", "Upgrades");

        UpgradeData[] upgrades = new UpgradeData[3];

        // Attack Damage +10%
        upgrades[0] = ScriptableObject.CreateInstance<UpgradeData>();
        upgrades[0].upgradeName = "⚔ +10% Attack";
        upgrades[0].description = "Increase bullet damage\nby 10%";
        upgrades[0].upgradeType = UpgradeType.AttackDamage;
        upgrades[0].value = 0.1f;
        AssetDatabase.CreateAsset(upgrades[0], $"{folder}/Upgrade_AttackDamage.asset");

        // Attack Speed +10%
        upgrades[1] = ScriptableObject.CreateInstance<UpgradeData>();
        upgrades[1].upgradeName = "⚡ +10% Atk Speed";
        upgrades[1].description = "Increase attack speed\nby 10%";
        upgrades[1].upgradeType = UpgradeType.AttackSpeed;
        upgrades[1].value = 0.1f;
        AssetDatabase.CreateAsset(upgrades[1], $"{folder}/Upgrade_AttackSpeed.asset");

        // Move Speed +20%
        upgrades[2] = ScriptableObject.CreateInstance<UpgradeData>();
        upgrades[2].upgradeName = "💨 +20% Move Speed";
        upgrades[2].description = "Increase movement speed\nby 20%";
        upgrades[2].upgradeType = UpgradeType.MoveSpeed;
        upgrades[2].value = 0.2f;
        AssetDatabase.CreateAsset(upgrades[2], $"{folder}/Upgrade_MoveSpeed.asset");

        AssetDatabase.SaveAssets();

        mgr.allUpgrades = upgrades;
        Debug.Log($"[LevelUpUISetup] Created 3 upgrade assets in {folder}");
    }
}
