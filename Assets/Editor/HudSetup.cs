using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

public class HudSetup : Editor
{
    [MenuItem("Survivor/Setup HUD")]
    public static void Setup()
    {
        Canvas canvas = Object.FindObjectOfType<Canvas>();
        if (canvas == null) { Debug.LogError("[HUD] No Canvas found!"); return; }

        // Remove old
        Transform old = canvas.transform.Find("HudRoot");
        if (old != null) DestroyImmediate(old.gameObject);

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // ---- HUD Root: top-center strip ----
        GameObject root = new GameObject("HudRoot");
        root.transform.SetParent(canvas.transform, false);
        RectTransform rootRect = root.AddComponent<RectTransform>();
        rootRect.anchorMin = new Vector2(0f, 1f);
        rootRect.anchorMax = new Vector2(1f, 1f);
        rootRect.pivot     = new Vector2(0.5f, 1f);
        rootRect.anchoredPosition = Vector2.zero;
        rootRect.sizeDelta = new Vector2(0f, 54f);

        // ---- Background strip ----
        Image bgImg = root.AddComponent<Image>();
        bgImg.color = new Color(0f, 0f, 0f, 0.55f);

        // ---- Level Text (left side) ----
        GameObject lvlGO = new GameObject("LevelText");
        lvlGO.transform.SetParent(root.transform, false);
        Text lvlText = lvlGO.AddComponent<Text>();
        lvlText.font = font;
        lvlText.text = "Lv.1";
        lvlText.fontSize = 22;
        lvlText.fontStyle = FontStyle.Bold;
        lvlText.color = new Color(1f, 0.85f, 0f);
        lvlText.alignment = TextAnchor.MiddleLeft;
        RectTransform lvlRect = lvlGO.GetComponent<RectTransform>();
        lvlRect.anchorMin = new Vector2(0f, 0f);
        lvlRect.anchorMax = new Vector2(0f, 1f);
        lvlRect.pivot = new Vector2(0f, 0.5f);
        lvlRect.anchoredPosition = new Vector2(12f, 0f);
        lvlRect.sizeDelta = new Vector2(80f, 0f);

        // ---- Timer Text (right side) ----
        GameObject timerGO = new GameObject("TimerText");
        timerGO.transform.SetParent(root.transform, false);
        Text timerText = timerGO.AddComponent<Text>();
        timerText.font = font;
        timerText.text = "00:00";
        timerText.fontSize = 22;
        timerText.fontStyle = FontStyle.Bold;
        timerText.color = Color.white;
        timerText.alignment = TextAnchor.MiddleRight;
        RectTransform timerRect = timerGO.GetComponent<RectTransform>();
        timerRect.anchorMin = new Vector2(1f, 0f);
        timerRect.anchorMax = new Vector2(1f, 1f);
        timerRect.pivot = new Vector2(1f, 0.5f);
        timerRect.anchoredPosition = new Vector2(-12f, 0f);
        timerRect.sizeDelta = new Vector2(100f, 0f);

        // ---- EXP Bar container (center) ----
        GameObject barContainer = new GameObject("ExpBarContainer");
        barContainer.transform.SetParent(root.transform, false);
        RectTransform containerRect = barContainer.AddComponent<RectTransform>();
        containerRect.anchorMin = new Vector2(0.15f, 0.18f);
        containerRect.anchorMax = new Vector2(0.85f, 0.82f);
        containerRect.offsetMin = containerRect.offsetMax = Vector2.zero;

        // Background
        GameObject barBgGO = new GameObject("ExpBarBg");
        barBgGO.transform.SetParent(barContainer.transform, false);
        Image barBgImg = barBgGO.AddComponent<Image>();
        barBgImg.color = new Color(0.15f, 0.15f, 0.15f, 1f);
        RectTransform barBgRect = barBgGO.GetComponent<RectTransform>();
        barBgRect.anchorMin = Vector2.zero;
        barBgRect.anchorMax = Vector2.one;
        barBgRect.offsetMin = barBgRect.offsetMax = Vector2.zero;

        // Fill
        GameObject barFillGO = new GameObject("ExpBarFill");
        barFillGO.transform.SetParent(barContainer.transform, false);
        Image barFillImg = barFillGO.AddComponent<Image>();
        barFillImg.color = new Color(1f, 0.85f, 0f); // yellow
        barFillImg.type = Image.Type.Filled;
        barFillImg.fillMethod = Image.FillMethod.Horizontal;
        barFillImg.fillAmount = 0f;
        RectTransform barFillRect = barFillGO.GetComponent<RectTransform>();
        barFillRect.anchorMin = Vector2.zero;
        barFillRect.anchorMax = Vector2.one;
        barFillRect.offsetMin = new Vector2(2f, 2f);
        barFillRect.offsetMax = new Vector2(-2f, -2f);

        // EXP label inside bar
        GameObject expLabelGO = new GameObject("ExpLabel");
        expLabelGO.transform.SetParent(barContainer.transform, false);
        Text expLabel = expLabelGO.AddComponent<Text>();
        expLabel.font = font;
        expLabel.text = "EXP";
        expLabel.fontSize = 13;
        expLabel.color = new Color(1f, 1f, 1f, 0.7f);
        expLabel.alignment = TextAnchor.MiddleCenter;
        RectTransform expLabelRect = expLabelGO.GetComponent<RectTransform>();
        expLabelRect.anchorMin = Vector2.zero;
        expLabelRect.anchorMax = Vector2.one;
        expLabelRect.offsetMin = expLabelRect.offsetMax = Vector2.zero;

        // ---- Attach HudUI ----
        HudUI hud = root.AddComponent<HudUI>();
        hud.Setup(lvlText, timerText, barFillImg, barBgImg, expLabel);

        EditorUtility.SetDirty(canvas.gameObject);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log("[HUD] HUD created successfully.");
    }
}
