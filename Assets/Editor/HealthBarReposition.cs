using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

public class HealthBarReposition : Editor
{
    [MenuItem("Survivor/Reposition Health Bar")]
    public static void Reposition()
    {
        Canvas canvas = Object.FindObjectOfType<Canvas>();
        if (canvas == null) { Debug.LogError("No Canvas!"); return; }

        Transform t = canvas.transform.Find("HealthBarRoot");
        if (t == null) { Debug.LogError("HealthBarRoot not found!"); return; }

        RectTransform rt = t.GetComponent<RectTransform>();
        rt.anchoredPosition = new Vector2(-20f, -82f);

        EditorUtility.SetDirty(t.gameObject);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log("[HealthBar] Repositioned to -82.");
    }
}
