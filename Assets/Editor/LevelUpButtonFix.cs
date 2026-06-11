using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor;

/// <summary>
/// Fixes: ensures EventSystem exists, rewires LevelUpManager button references,
/// and verifies panel is properly set up for clicking.
/// Run via menu: Survivor -> Fix Level Up Buttons
/// </summary>
public class LevelUpButtonFix : Editor
{
    [MenuItem("Survivor/Fix Level Up Buttons")]
    public static void Fix()
    {
        // 1. Ensure EventSystem exists
        EventSystem es = Object.FindObjectOfType<EventSystem>();
        if (es == null)
        {
            GameObject esGO = new GameObject("EventSystem");
            esGO.AddComponent<EventSystem>();
            esGO.AddComponent<StandaloneInputModule>();
            Debug.Log("[Fix] Created EventSystem");
        }
        else
        {
            Debug.Log("[Fix] EventSystem already exists: " + es.name);
        }

        // 2. Find LevelUpManager
        LevelUpManager mgr = Object.FindObjectOfType<LevelUpManager>(true);
        if (mgr == null) { Debug.LogError("[Fix] LevelUpManager not found!"); return; }

        // 3. Find LevelUpPanel
        GameObject panel = null;
        Canvas[] canvases = Object.FindObjectsOfType<Canvas>(true);
        foreach (var c in canvases)
        {
            Transform t = c.transform.Find("LevelUpPanel");
            if (t != null) { panel = t.gameObject; break; }
        }
        if (panel == null) { Debug.LogError("[Fix] LevelUpPanel not found under any Canvas!"); return; }

        mgr.levelUpPanel = panel;
        Debug.Log("[Fix] Wired levelUpPanel: " + panel.name);

        // 4. Find buttons and texts inside panel
        Button[] buttons = new Button[3];
        Text[] titles = new Text[3];
        Text[] descs = new Text[3];

        for (int i = 0; i < 3; i++)
        {
            Transform btnT = panel.transform.Find($"UpgradeButton_{i}");
            if (btnT == null) { Debug.LogError($"[Fix] UpgradeButton_{i} not found!"); return; }

            buttons[i] = btnT.GetComponent<Button>();
            if (buttons[i] == null) { Debug.LogError($"[Fix] Button component missing on UpgradeButton_{i}"); return; }

            // Make sure button has Navigation.None so it doesn't auto-select
            Navigation nav = buttons[i].navigation;
            nav.mode = Navigation.Mode.None;
            buttons[i].navigation = nav;

            // Make sure button is interactable
            buttons[i].interactable = true;

            // Clear old listeners
            buttons[i].onClick.RemoveAllListeners();

            Transform titleT = btnT.Find("Title");
            Transform descT = btnT.Find("Desc");
            if (titleT != null) titles[i] = titleT.GetComponent<Text>();
            if (descT != null) descs[i] = descT.GetComponent<Text>();

            Debug.Log($"[Fix] Found button {i}: {btnT.name}, interactable={buttons[i].interactable}");
        }

        mgr.optionButtons = buttons;
        mgr.optionTitles = titles;
        mgr.optionDescs = descs;

        // 5. Make sure panel's RaycastTarget is set (Image blocks raycasts)
        Image panelImg = panel.GetComponent<Image>();
        if (panelImg != null) panelImg.raycastTarget = true;

        // 6. Ensure Canvas has GraphicRaycaster
        Canvas canvas = panel.GetComponentInParent<Canvas>();
        if (canvas != null && canvas.GetComponent<GraphicRaycaster>() == null)
        {
            canvas.gameObject.AddComponent<GraphicRaycaster>();
            Debug.Log("[Fix] Added GraphicRaycaster to Canvas");
        }

        // Mark dirty
        EditorUtility.SetDirty(mgr);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log("[Fix] Done! Save the scene (Ctrl+S) and Play.");
    }
}
