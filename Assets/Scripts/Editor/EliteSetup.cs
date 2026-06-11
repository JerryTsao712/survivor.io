using UnityEngine;
using UnityEditor;
using System.IO;

public class EliteSetup : MonoBehaviour
{
    [MenuItem("Tools/Setup Elite Enemy and Stats")]
    public static void Setup()
    {
        Directory.CreateDirectory("Assets/Prefabs");
        Directory.CreateDirectory("Assets/Sprites");

        // ── Green Elite sprites ───────────────────────────────────────────────
        Sprite sBody   = SaveSprite("spr_elite_body",   MakeCircle(new Color(0.1f, 0.85f, 0.2f), 28));
        Sprite sEye    = SaveSprite("spr_elite_eye",    MakeCircle(Color.white, 10));
        Sprite sPupil  = SaveSprite("spr_elite_pupil",  MakeCircle(new Color(0.05f, 0.3f, 0.05f), 6));

        // Load orb prefab for reference
        var orbPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/ExpOrb.prefab");

        // ── Elite prefab ─────────────────────────────────────────────────────
        var go = new GameObject("EnemyElite");
        go.tag = "Enemy";

        SetSR(go, sBody, 2);
        go.transform.localScale = Vector3.one * 1.4f; // bigger than red

        var eye = Child(go, "Eye");
        eye.transform.localPosition = new Vector3(0.28f, 0.1f, 0f);
        eye.transform.localScale    = Vector3.one * 0.32f;
        SetSR(eye, sEye, 3);

        var pupil = Child(eye, "Pupil");
        pupil.transform.localPosition = new Vector3(0.22f, 0f, 0f);
        pupil.transform.localScale    = Vector3.one * 0.45f;
        SetSR(pupil, sPupil, 4);

        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f; rb.freezeRotation = true;
        var col = go.AddComponent<CircleCollider2D>(); col.radius = 0.5f;
        go.AddComponent<EnemyController>();
        var eh = go.AddComponent<EnemyHealth>();
        eh.maxHealth = 50f;
        eh.expDrop   = 30f;
        if (orbPrefab != null) eh.expOrbPrefab = orbPrefab;

        var elitePrefab = PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/EnemyElite.prefab");
        DestroyImmediate(go);

        // ── Patch red enemy prefab: maxHealth = 20 ───────────────────────────
        var redPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemy.prefab");
        if (redPrefab != null)
        {
            var reh = redPrefab.GetComponent<EnemyHealth>();
            if (reh != null) { reh.maxHealth = 20f; EditorUtility.SetDirty(redPrefab); }
        }

        // ── Patch bullet prefab: damage = 10 ─────────────────────────────────
        var bulletPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Bullet.prefab");
        if (bulletPrefab != null)
        {
            var b = bulletPrefab.GetComponent<Bullet>();
            if (b != null) { b.damage = 10f; EditorUtility.SetDirty(bulletPrefab); }
        }

        // ── Wire EnemySpawner ─────────────────────────────────────────────────
        var spawnerGO = GameObject.Find("EnemySpawner");
        if (spawnerGO != null)
        {
            var spawner = spawnerGO.GetComponent<EnemySpawner>();
            if (spawner != null)
            {
                spawner.elitePrefab = elitePrefab;
                EditorUtility.SetDirty(spawner);
            }
        }

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[EliteSetup] Done! Elite prefab created, stats patched.");
    }

    static Sprite SaveSprite(string name, Texture2D tex)
    {
        string path = $"Assets/Sprites/{name}.png";
        File.WriteAllBytes(path, tex.EncodeToPNG());
        DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path);
        var ti = (TextureImporter)AssetImporter.GetAtPath(path);
        ti.textureType         = TextureImporterType.Sprite;
        ti.spritePixelsPerUnit = 48f;
        ti.alphaIsTransparency = true;
        ti.filterMode          = FilterMode.Bilinear;
        ti.mipmapEnabled       = false;
        ti.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static Texture2D MakeCircle(Color color, int radius)
    {
        int size = radius * 2;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        var pixels = new Color[size * size];
        var center = new Vector2(radius - 0.5f, radius - 0.5f);
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), center);
                float a = Mathf.Clamp01(radius - 1.5f - d + 1f);
                var c = color; c.a *= a;
                pixels[y * size + x] = c;
            }
        tex.SetPixels(pixels); tex.Apply();
        return tex;
    }

    static GameObject Child(GameObject parent, string name)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        return go;
    }

    static void SetSR(GameObject go, Sprite sprite, int order)
    {
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = order;
    }
}
