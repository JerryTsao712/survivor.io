using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using System.IO;

public class MinimapSetup : MonoBehaviour
{
    [MenuItem("Tools/Setup Minimap")]
    public static void Setup()
    {
        // ── 1. RenderTexture asset ───────────────────────────────────────────────
        Directory.CreateDirectory("Assets/Textures");
        string rtPath = "Assets/Textures/MinimapRT.renderTexture";
        RenderTexture rt = AssetDatabase.LoadAssetAtPath<RenderTexture>(rtPath);
        if (rt == null)
        {
            rt = new RenderTexture(512, 512, 16);
            rt.name = "MinimapRT";
            AssetDatabase.CreateAsset(rt, rtPath);
        }

        // ── 2. Minimap Camera ─────────────────────────────────────────────────
        GameObject camGO = GameObject.Find("MinimapCamera");
        if (camGO == null) camGO = new GameObject("MinimapCamera");

        Camera cam = camGO.GetComponent<Camera>();
        if (cam == null) cam = camGO.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 82f;          // covers full map radius (80) with small margin
        cam.targetTexture = rt;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.05f, 0.05f, 0.05f, 1f);
        cam.cullingMask = ~0;                 // render everything
        cam.depth = -10;
        camGO.transform.position = new Vector3(0f, 0f, -50f);

        if (camGO.GetComponent<MinimapFollow>() == null)
            camGO.AddComponent<MinimapFollow>();

        // ── 3. UI: RawImage in bottom-left ───────────────────────────────────────
        GameObject canvasGO = GameObject.Find("Canvas");
        if (canvasGO == null) { Debug.LogError("[MinimapSetup] Canvas not found!"); return; }

        Transform existing = canvasGO.transform.Find("MinimapContainer");
        GameObject container;
        if (existing == null)
        {
            container = new GameObject("MinimapContainer", typeof(RectTransform));
            container.transform.SetParent(canvasGO.transform, false);
        }
        else container = existing.gameObject;

        RectTransform crt = container.GetComponent<RectTransform>();
        crt.anchorMin = new Vector2(0f, 0f);
        crt.anchorMax = new Vector2(0f, 0f);
        crt.pivot     = new Vector2(0f, 0f);
        crt.sizeDelta = new Vector2(180f, 180f);
        crt.anchoredPosition = new Vector2(24f, 24f);

        // background frame (slightly darker border)
        Image frame = container.GetComponent<Image>();
        if (frame == null) frame = container.AddComponent<Image>();
        frame.color = new Color(0f, 0f, 0f, 0.7f);

        Transform rawT = container.transform.Find("MinimapRawImage");
        GameObject rawGO;
        if (rawT == null)
        {
            rawGO = new GameObject("MinimapRawImage", typeof(RectTransform));
            rawGO.transform.SetParent(container.transform, false);
        }
        else rawGO = rawT.gameObject;

        RectTransform rawRT = rawGO.GetComponent<RectTransform>();
        rawRT.anchorMin = Vector2.zero;
        rawRT.anchorMax = Vector2.one;
        rawRT.offsetMin = new Vector2(4, 4);
        rawRT.offsetMax = new Vector2(-4, -4);

        RawImage raw = rawGO.GetComponent<RawImage>();
        if (raw == null) raw = rawGO.AddComponent<RawImage>();
        raw.texture = rt;
        raw.color = new Color(1f, 1f, 1f, 0.7f); // 70% opacity

        EditorUtility.SetDirty(camGO);
        EditorUtility.SetDirty(container);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[MinimapSetup] Done! Minimap camera + UI created at bottom-left, 70% opacity.");
    }
}
