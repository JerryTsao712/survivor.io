using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;

public class PlayerBodySetup : MonoBehaviour
{
    [MenuItem("Tools/Setup Player Body")]
    public static void Setup()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player == null) { Debug.LogError("[PlayerBodySetup] Player not found!"); return; }

        // Remove existing SpriteRenderer on Player root (was invisible anyway)
        var rootSR = player.GetComponent<SpriteRenderer>();
        if (rootSR != null) Object.DestroyImmediate(rootSR);

        // --- Body ---
        GameObject body = GetOrCreate("Body", player.transform);
        body.transform.localPosition = Vector3.zero;
        body.transform.localScale = Vector3.one;

        var bodySR = GetOrAddComponent<SpriteRenderer>(body);
        bodySR.sprite = CreateCircleSprite(new Color(0.2f, 0.6f, 1f), 24); // blue
        bodySR.sortingOrder = 2;

        // --- Eye direction indicator ---
        GameObject eye = GetOrCreate("Eye", body.transform);
        eye.transform.localPosition = new Vector3(0.28f, 0.1f, 0f);
        eye.transform.localScale = new Vector3(0.35f, 0.35f, 1f);

        var eyeSR = GetOrAddComponent<SpriteRenderer>(eye);
        eyeSR.sprite = CreateCircleSprite(Color.white, 12);
        eyeSR.sortingOrder = 3;

        // Pupil
        GameObject pupil = GetOrCreate("Pupil", eye.transform);
        pupil.transform.localPosition = new Vector3(0.15f, 0f, 0f);
        pupil.transform.localScale = new Vector3(0.5f, 0.5f, 1f);

        var pupilSR = GetOrAddComponent<SpriteRenderer>(pupil);
        pupilSR.sprite = CreateCircleSprite(Color.black, 8);
        pupilSR.sortingOrder = 4;

        // --- Gun barrel ---
        GameObject gun = GetOrCreate("Gun", body.transform);
        gun.transform.localPosition = new Vector3(0.35f, 0f, 0f);
        gun.transform.localScale = new Vector3(0.55f, 0.22f, 1f);

        var gunSR = GetOrAddComponent<SpriteRenderer>(gun);
        gunSR.sprite = CreateSquareSprite(new Color(0.3f, 0.3f, 0.35f));
        gunSR.sortingOrder = 2;

        // --- PlayerVisual to rotate body toward nearest enemy ---
        var visual = GetOrAddComponent<PlayerVisual>(player);
        visual.bodyRoot = body.transform;

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log("[PlayerBodySetup] Done!");
    }

    static GameObject GetOrCreate(string name, Transform parent)
    {
        Transform t = parent.Find(name);
        if (t != null) return t.gameObject;
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        return go;
    }

    static T GetOrAddComponent<T>(GameObject go) where T : Component
    {
        T c = go.GetComponent<T>();
        return c != null ? c : go.AddComponent<T>();
    }

    static Sprite CreateCircleSprite(Color color, int radius)
    {
        int size = radius * 2;
        Texture2D tex = new Texture2D(size, size);
        tex.filterMode = FilterMode.Bilinear;
        Color[] pixels = new Color[size * size];
        Vector2 center = new Vector2(radius, radius);
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                pixels[y * size + x] = Vector2.Distance(new Vector2(x, y), center) <= radius - 1f
                    ? color : Color.clear;
        tex.SetPixels(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    static Sprite CreateSquareSprite(Color color)
    {
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, color);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1);
    }
}
#endif
