using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

public class PauseSetup : MonoBehaviour
{
    [MenuItem("Tools/Setup Pause and Restart")]
    public static void Setup()
    {
        var canvasGO = GameObject.Find("Canvas");
        if (canvasGO == null) { Debug.LogError("Canvas not found"); return; }
        Canvas canvas = canvasGO.GetComponent<Canvas>();

        // ── Try to find existing DeathPanel for style reference ────────────────
        Transform deathPanelT = canvasGO.transform.Find("DeathPanel");
        Color bgColor = new Color(0f, 0f, 0f, 0.75f);
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // ── Build PausePanel ────────────────────────────────────────────────────
        GameObject pausePanel = CreatePanel(canvasGO.transform, "PausePanel", bgColor);

        Text title = CreateText(pausePanel.transform, "PauseTitle", "PAUSED", 48, new Vector2(0, 120), font);
        Text timeText = CreateText(pausePanel.transform, "PauseSurvivalTime", "Survived: 00:00", 28, new Vector2(0, 40), font);
        Text bestText = CreateText(pausePanel.transform, "PauseHighScore", "Highest Score: 00:00", 28, new Vector2(0, 0), font);
        Text hint = CreateText(pausePanel.transform, "PauseHint", "Press ESC to resume", 22, new Vector2(0, -60), font);
        hint.color = new Color(1f, 1f, 1f, 0.7f);

        pausePanel.SetActive(false);

        // ── Wire into PauseManager ───────────────────────────────────────────────
        var pmGO = GameObject.Find("PauseManager");
        if (pmGO == null)
        {
            pmGO = new GameObject("PauseManager");
        }
        PauseManager pm = pmGO.GetComponent<PauseManager>();
        if (pm == null) pm = pmGO.AddComponent<PauseManager>();
        pm.Setup(pausePanel, timeText, bestText);

        // ── Patch DeathPanel: add restart hint text if missing ──────────────────
        if (deathPanelT != null)
        {
            Transform existingHint = deathPanelT.Find("RestartHint");
            Text restartHint;
            if (existingHint == null)
            {
                restartHint = CreateText(deathPanelT, "RestartHint", "Press R to restart", 22, new Vector2(0, -100), font);
                restartHint.color = new Color(1f, 1f, 1f, 0.7f);
            }
            else
            {
                restartHint = existingHint.GetComponent<Text>();
                restartHint.text = "Press R to restart";
            }

            GameManager gm = FindObjectOfType<GameManager>();
            if (gm != null)
            {
                var field = typeof(GameManager).GetField("restartHintText",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                field?.SetValue(gm, restartHint);
                EditorUtility.SetDirty(gm);
            }
        }
        else
        {
            Debug.LogWarning("[PauseSetup] DeathPanel not found — restart hint not wired automatically.");
        }

        EditorUtility.SetDirty(pmGO);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log("[PauseSetup] Done! PausePanel created and wired.");
    }

    static GameObject CreatePanel(Transform parent, string name, Color bg)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        Image img = go.AddComponent<Image>();
        img.color = bg;
        return go;
    }

    static Text CreateText(Transform parent, string name, string content, int size, Vector2 pos, Font font)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(600, 60);
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;

        Text txt = go.AddComponent<Text>();
        txt.text = content;
        txt.font = font;
        txt.fontSize = size;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = Color.white;
        return txt;
    }
}
