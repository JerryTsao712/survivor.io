using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;

public class ExpSetup : MonoBehaviour
{
    [MenuItem("Tools/Setup EXP System")]
    public static void Setup()
    {
        // --- Build ExpOrb Prefab ---
        System.IO.Directory.CreateDirectory("Assets/Prefabs");

        GameObject orbGO = new GameObject("ExpOrb");

        var sr = orbGO.AddComponent<SpriteRenderer>();
        sr.sprite = CreateCircleSprite(new Color(0.4f, 1f, 0.4f), 8);
        sr.sortingOrder = 2;
        orbGO.transform.localScale = new Vector3(0.35f, 0.35f, 1f);

        var col = orbGO.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.5f;

        orbGO.AddComponent<ExpOrb>();

        GameObject orbPrefab = PrefabUtility.SaveAsPrefabAsset(orbGO, "Assets/Prefabs/ExpOrb.prefab");
        DestroyImmediate(orbGO);

        // --- Add PlayerLevel to Player ---
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null && player.GetComponent<PlayerLevel>() == null)
            player.AddComponent<PlayerLevel>();

        // --- Wire expOrbPrefab into all EnemyHealth components in scene ---
        EnemyHealth[] enemies = Object.FindObjectsOfType<EnemyHealth>();
        foreach (var eh in enemies)
        {
            eh.expOrbPrefab = orbPrefab;
            EditorUtility.SetDirty(eh);
        }

        // --- Wire into EnemyHealth on the Enemy prefab if any ---
        // Also save EnemyHealth prefab reference for future spawned enemies via GameSetup defaults
        // (handled by ShooterSetup re-run or manual assignment)

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"[ExpSetup] Done! Wired {enemies.Length} enemies with ExpOrb prefab.");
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
}
#endif
