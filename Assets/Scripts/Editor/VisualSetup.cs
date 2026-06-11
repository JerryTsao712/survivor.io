using UnityEngine;
using UnityEditor;
using System.IO;

public class VisualSetup : MonoBehaviour
{
    [MenuItem("Tools/Setup Visuals and Spawner")]
    public static void Setup()
    {
        Directory.CreateDirectory("Assets/Prefabs");
        Directory.CreateDirectory("Assets/Sprites");

        // ── Sprites (saved as PNG assets so Prefabs can reference them) ───────
        Sprite sCircleYellow  = SaveAndLoadSprite("spr_bullet",       MakeCircle(new Color(1f,0.95f,0.3f), 12));
        Sprite sGlowOrange    = SaveAndLoadSprite("spr_bullet_glow",  MakeCircle(new Color(1f,0.7f,0f,0.4f), 20));
        Sprite sDiamond       = SaveAndLoadSprite("spr_orb",          MakeDiamond(new Color(0.2f,1f,0.5f), 12));
        Sprite sRingGreen     = SaveAndLoadSprite("spr_orb_ring",     MakeCircle(new Color(0.5f,1f,0.7f,0.25f), 20));
        Sprite sEnemyBody     = SaveAndLoadSprite("spr_enemy_body",   MakeCircle(new Color(0.9f,0.15f,0.15f), 24));
        Sprite sEnemyEye      = SaveAndLoadSprite("spr_enemy_eye",    MakeCircle(Color.white, 10));
        Sprite sEnemyPupil    = SaveAndLoadSprite("spr_enemy_pupil",  MakeCircle(Color.black, 6));

        // ── 1. Bullet Prefab ──────────────────────────────────────────────────
        GameObject bulletGO = new GameObject("Bullet");
        bulletGO.transform.localScale = Vector3.one * 0.3f;
        SetSR(bulletGO, sCircleYellow, 5);

        GameObject glow = Child(bulletGO, "Glow");
        glow.transform.localScale = Vector3.one * 2.5f;
        SetSR(glow, sGlowOrange, 4);

        var rb = bulletGO.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f; rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        var bc = bulletGO.AddComponent<CircleCollider2D>(); bc.isTrigger = true;
        bulletGO.AddComponent<Bullet>();

        var bulletPrefab = Save(bulletGO, "Assets/Prefabs/Bullet.prefab");

        // ── 2. ExpOrb Prefab ──────────────────────────────────────────────────
        GameObject orbGO = new GameObject("ExpOrb");
        orbGO.transform.localScale = Vector3.one * 0.45f;
        SetSR(orbGO, sDiamond, 3);

        GameObject ring = Child(orbGO, "Ring");
        ring.transform.localScale = Vector3.one * 2.8f;
        SetSR(ring, sRingGreen, 2);

        var oc = orbGO.AddComponent<CircleCollider2D>(); oc.isTrigger = true; oc.radius = 0.5f;
        orbGO.AddComponent<ExpOrb>();
        orbGO.AddComponent<OrbAnimator>();

        var orbPrefab = Save(orbGO, "Assets/Prefabs/ExpOrb.prefab");

        // ── 3. Enemy Prefab ───────────────────────────────────────────────────
        GameObject enemyGO = new GameObject("Enemy");
        enemyGO.tag = "Enemy";
        SetSR(enemyGO, sEnemyBody, 2);

        // Eye
        GameObject eye = Child(enemyGO, "Eye");
        eye.transform.localPosition = new Vector3(0.3f, 0.1f, 0f);
        eye.transform.localScale    = Vector3.one * 0.4f;
        SetSR(eye, sEnemyEye, 3);

        // Pupil
        GameObject pupil = Child(eye, "Pupil");
        pupil.transform.localPosition = new Vector3(0.25f, 0f, 0f);
        pupil.transform.localScale    = Vector3.one * 0.45f;
        SetSR(pupil, sEnemyPupil, 4);

        var erb = enemyGO.AddComponent<Rigidbody2D>();
        erb.gravityScale = 0f; erb.freezeRotation = true;
        var ecol = enemyGO.AddComponent<CircleCollider2D>(); ecol.radius = 0.5f;
        enemyGO.AddComponent<EnemyController>();
        var eh = enemyGO.AddComponent<EnemyHealth>();
        eh.expOrbPrefab = orbPrefab;

        var enemyPrefab = Save(enemyGO, "Assets/Prefabs/Enemy.prefab");

        // ── 4. Wire Player's AutoShooter ──────────────────────────────────────
        var player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            var shooter = player.GetComponent<AutoShooter>();
            if (shooter != null) { shooter.bulletPrefab = bulletPrefab; EditorUtility.SetDirty(shooter); }
        }

        // ── 5. EnemySpawner ───────────────────────────────────────────────────
        var spawnerGO = GameObject.Find("EnemySpawner") ?? new GameObject("EnemySpawner");
        var spawner   = spawnerGO.GetComponent<EnemySpawner>() ?? spawnerGO.AddComponent<EnemySpawner>();
        spawner.enemyPrefab = enemyPrefab;
        EditorUtility.SetDirty(spawner);

        // Remove old hand-placed enemies
        foreach (var e in FindObjectsOfType<EnemyController>())
            DestroyImmediate(e.gameObject);

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[VisualSetup] Done!");
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    static Sprite SaveAndLoadSprite(string name, Texture2D tex)
    {
        string pngPath = $"Assets/Sprites/{name}.png";
        File.WriteAllBytes(pngPath, tex.EncodeToPNG());
        DestroyImmediate(tex);
        AssetDatabase.ImportAsset(pngPath);

        // Set to Sprite import mode
        var ti = (TextureImporter)AssetImporter.GetAtPath(pngPath);
        ti.textureType        = TextureImporterType.Sprite;
        ti.spritePixelsPerUnit = 48f;
        ti.alphaIsTransparency = true;
        ti.filterMode         = FilterMode.Bilinear;
        ti.mipmapEnabled      = false;
        ti.SaveAndReimport();

        return AssetDatabase.LoadAssetAtPath<Sprite>(pngPath);
    }

    static GameObject Save(GameObject go, string path)
    {
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        DestroyImmediate(go);
        return prefab;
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

    // ── Texture generators ────────────────────────────────────────────────────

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
                float a = Mathf.Clamp01(radius - 1.5f - d + 1f); // anti-alias edge
                var c = color; c.a *= a;
                pixels[y * size + x] = c;
            }
        tex.SetPixels(pixels); tex.Apply();
        return tex;
    }

    static Texture2D MakeDiamond(Color color, int half)
    {
        int size = half * 2;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        var pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Abs(x - half + 0.5f) / half;
                float dy = Mathf.Abs(y - half + 0.5f) / half;
                float edge = dx + dy;
                float a = Mathf.Clamp01((0.97f - edge) * half);
                var c = color; c.a *= a;
                pixels[y * size + x] = c;
            }
        tex.SetPixels(pixels); tex.Apply();
        return tex;
    }
}
