using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;

public class ShooterSetup : MonoBehaviour
{
    [MenuItem("Tools/Setup Shooter System")]
    public static void Setup()
    {
        // --- Build Bullet Prefab ---
        string prefabPath = "Assets/Prefabs/Bullet.prefab";
        System.IO.Directory.CreateDirectory("Assets/Prefabs");

        GameObject bulletGO = new GameObject("Bullet");

        // Sprite
        var sr = bulletGO.AddComponent<SpriteRenderer>();
        sr.sprite = CreateCircleSprite(Color.yellow, 8);
        sr.sortingOrder = 2;
        bulletGO.transform.localScale = new Vector3(0.3f, 0.3f, 1f);

        // Physics — isTrigger so it doesn't push enemies
        var rb = bulletGO.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        var col = bulletGO.AddComponent<CircleCollider2D>();
        col.isTrigger = true;

        bulletGO.AddComponent<Bullet>();

        // Save prefab
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(bulletGO, prefabPath);
        DestroyImmediate(bulletGO);

        // --- Add EnemyHealth to all enemies ---
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (var e in enemies)
        {
            if (e.GetComponent<EnemyHealth>() == null)
                e.AddComponent<EnemyHealth>();
        }

        // --- Add AutoShooter to Player ---
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            AutoShooter shooter = player.GetComponent<AutoShooter>();
            if (shooter == null) shooter = player.AddComponent<AutoShooter>();
            shooter.bulletPrefab = prefab;
        }

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[ShooterSetup] Done! Bullet prefab created, AutoShooter added to Player.");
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
                pixels[y * size + x] = (Vector2.Distance(new Vector2(x, y), center) <= radius - 1f)
                    ? color : Color.clear;
        tex.SetPixels(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
}
#endif
