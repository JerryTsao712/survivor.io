using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

public class DeathScreenSetup : Editor
{
    [MenuItem("Survivor/Setup Death Screen")]
    public static void Setup()
    {
        // Find canvas
        Canvas canvas = Object.FindObjectOfType<Canvas>();
        if (canvas == null) { Debug.LogError("[DeathScreen] No Canvas found!"); return; }

        // Remove old
        Transform old = canvas.transform.Find("DeathPanel");
        if (old != null) DestroyImmediate(old.gameObject);

        GameObject oldMgr = GameObject.Find("GameManager");
        if (oldMgr != null) DestroyImmediate(oldMgr);

        // ---- GameManager ----
        GameObject mgrGO = new GameObject("GameManager");
        GameManager gm = mgrGO.AddComponent<GameManager>();

        // ---- Full-screen dark overlay ----
        GameObject panel = new GameObject("DeathPanel");
        panel.transform.SetParent(canvas.transform, false);
        Image panelImg = panel.AddComponent<Image>();
        panelImg.color = new Color(0f, 0f, 0f, 0.78f);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = panelRect.offsetMax = Vector2.zero;

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // ---- "YOU'RE DEAD!" ----
        Text deadText = MakeText(panel, "DeadLabel", "YOU'RE DEAD!",
            font, 72, FontStyle.Bold, Color.red,
            new Vector2(0.5f, 0.7f), new Vector2(600f, 100f));

        // ---- Survived time ----
        Text timeText = MakeText(panel, "TimeText", "Survived: 00:00",
            font, 28, FontStyle.Normal, Color.white,
            new Vector2(0.5f, 0.55f), new Vector2(500f, 50f));

        // ---- High score ----
        Text highText = MakeText(panel, "HighScoreText", "Highest Score: 00:00",
            font, 24, FontStyle.Normal, new Color(1f, 0.85f, 0.2f),
            new Vector2(0.5f, 0.46f), new Vector2(500f, 40f));

        // ---- Restart button ----
        GameObject btnGO = new GameObject("RestartButton");
        btnGO.transform.SetParent(panel.transform, false);
        Image btnImg = btnGO.AddComponent<Image>();
        btnImg.color = new Color(0.15f, 0.55f, 0.15f);
        Button btn = btnGO.AddComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.highlightedColor = new Color(0.25f, 0.75f, 0.25f);
        cb.pressedColor     = new Color(0.08f, 0.35f, 0.08f);
        btn.colors = cb;
        RectTransform btnRect = btnGO.GetComponent<RectTransform>();
        btnRect.anchorMin = btnRect.anchorMax = new Vector2(0.5f, 0.32f);
        btnRect.sizeDelta = new Vector2(220f, 60f);
        btnRect.anchoredPosition = Vector2.zero;

        MakeText(btnGO, "BtnLabel", "RESTART",
            font, 28, FontStyle.Bold, Color.white,
            new Vector2(0.5f, 0.5f), new Vector2(220f, 60f), true);

        // ---- Wire up GameManager ----
        gm.Setup(panel, timeText, highText, btn);

        EditorUtility.SetDirty(mgrGO);
        EditorUtility.SetDirty(canvas.gameObject);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log("[DeathScreen] Death screen created successfully.");
    }

    static Text MakeText(GameObject parent, string name, string content,
        Font font, int size, FontStyle style, Color color,
        Vector2 anchor, Vector2 sizeDelta, bool fillParent = false)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        Text t = go.AddComponent<Text>();
        t.font = font;
        t.text = content;
        t.fontSize = size;
        t.fontStyle = style;
        t.color = color;
        t.alignment = TextAnchor.MiddleCenter;
        t.resizeTextForBestFit = false;
        RectTransform r = go.GetComponent<RectTransform>();
        if (fillParent)
        {
            r.anchorMin = Vector2.zero;
            r.anchorMax = Vector2.one;
            r.offsetMin = r.offsetMax = Vector2.zero;
        }
        else
        {
            r.anchorMin = r.anchorMax = anchor;
            r.sizeDelta = sizeDelta;
            r.anchoredPosition = Vector2.zero;
        }
        return t;
    }
}
