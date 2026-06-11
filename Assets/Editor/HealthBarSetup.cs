using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

public class HealthBarSetup : Editor
{
    [MenuItem("Survivor/Setup Health Bar")]
    public static void Setup()
    {
        // Find existing Canvas
        Canvas canvas = Object.FindObjectOfType<Canvas>();
        if (canvas == null) { Debug.LogError("[HealthBar] No Canvas found!"); return; }

        // Remove old if exists
        Transform old = canvas.transform.Find("HealthBarRoot");
        if (old != null) DestroyImmediate(old.gameObject);

        // ---- Root anchor: top-right ----
        GameObject root = new GameObject("HealthBarRoot");
        root.transform.SetParent(canvas.transform, false);
        RectTransform rootRect = root.AddComponent<RectTransform>();
        rootRect.anchorMin = new Vector2(1f, 1f);
        rootRect.anchorMax = new Vector2(1f, 1f);
        rootRect.pivot     = new Vector2(1f, 1f);
        rootRect.anchoredPosition = new Vector2(-20f, -20f);
        rootRect.sizeDelta = new Vector2(220f, 44f);

        // ---- Background ----
        GameObject bg = new GameObject("BG");
        bg.transform.SetParent(root.transform, false);
        Image bgImg = bg.AddComponent<Image>();
        bgImg.color = new Color(0.1f, 0.1f, 0.1f, 0.85f);
        RectTransform bgRect = bg.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = bgRect.offsetMax = Vector2.zero;

        // ---- Fill ----
        GameObject fillGO = new GameObject("Fill");
        fillGO.transform.SetParent(root.transform, false);
        Image fillImg = fillGO.AddComponent<Image>();
        fillImg.color = new Color(0.2f, 0.85f, 0.3f);
        fillImg.type = Image.Type.Filled;
        fillImg.fillMethod = Image.FillMethod.Horizontal;
        fillImg.fillAmount = 1f;
        RectTransform fillRect = fillGO.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = new Vector2(3f, 3f);
        fillRect.offsetMax = new Vector2(-3f, -3f);

        // ---- HP Text ----
        GameObject textGO = new GameObject("HPText");
        textGO.transform.SetParent(root.transform, false);
        Text txt = textGO.AddComponent<Text>();
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = 16;
        txt.fontStyle = FontStyle.Bold;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = Color.white;
        txt.text = "100 / 100";
        RectTransform txtRect = textGO.GetComponent<RectTransform>();
        txtRect.anchorMin = Vector2.zero;
        txtRect.anchorMax = Vector2.one;
        txtRect.offsetMin = txtRect.offsetMax = Vector2.zero;

        // ---- Heart icon label ----
        GameObject labelGO = new GameObject("Label");
        labelGO.transform.SetParent(root.transform, false);
        Text label = labelGO.AddComponent<Text>();
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontSize = 14;
        label.alignment = TextAnchor.MiddleLeft;
        label.color = new Color(1f, 0.4f, 0.4f);
        label.text = "♥ HP";
        RectTransform labelRect = labelGO.GetComponent<RectTransform>();
        labelRect.anchorMin = new Vector2(0f, 0f);
        labelRect.anchorMax = new Vector2(0f, 1f);
        labelRect.pivot = new Vector2(0f, 0.5f);
        labelRect.anchoredPosition = new Vector2(-50f, 0f);
        labelRect.sizeDelta = new Vector2(48f, 0f);

        // ---- Attach HealthBarUI script ----
        HealthBarUI hbUI = root.AddComponent<HealthBarUI>();
        hbUI.Setup(fillImg, txt);

        EditorUtility.SetDirty(canvas.gameObject);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log("[HealthBar] Health bar created in top-right corner.");
    }
}
