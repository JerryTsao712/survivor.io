using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;

public class GameSetup : MonoBehaviour
{
    [MenuItem("Tools/Setup Survivor Scene")]
    public static void SetupScene()
    {
        // --- Player ---
        GameObject player = GameObject.FindWithTag("Player");
        if (player == null)
        {
            player = new GameObject("Player");
            player.tag = "Player";
        }

        if (player.GetComponent<SpriteRenderer>() == null)
        {
            var sr = player.AddComponent<SpriteRenderer>();
            sr.sprite = CreateCircleSprite(Color.cyan, 32);
            sr.sortingOrder = 1;
        }

        Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();
        if (playerRb == null) playerRb = player.AddComponent<Rigidbody2D>();
        playerRb.gravityScale = 0f;
        playerRb.freezeRotation = true;

        if (player.GetComponent<CircleCollider2D>() == null)
            player.AddComponent<CircleCollider2D>();

        if (player.GetComponent<PlayerController>() == null)
            player.AddComponent<PlayerController>();

        player.transform.position = Vector3.zero;

        // --- Camera ---
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject camGO = new GameObject("Main Camera");
            camGO.tag = "MainCamera";
            cam = camGO.AddComponent<Camera>();
            camGO.AddComponent<AudioListener>();
        }
        cam.orthographic = true;
        cam.orthographicSize = 7f;
        cam.transform.position = new Vector3(0f, 0f, -10f);

        CameraFollow cf = cam.GetComponent<CameraFollow>();
        if (cf == null) cf = cam.gameObject.AddComponent<CameraFollow>();
        cf.target = player.transform;

        // --- Enemy ---
        SpawnEnemy(new Vector3(5f, 5f, 0f));
        SpawnEnemy(new Vector3(-5f, 3f, 0f));
        SpawnEnemy(new Vector3(3f, -6f, 0f));

        // --- Ground ---
        SetupGround();

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log("[GameSetup] Scene setup complete!");
    }

    static void SpawnEnemy(Vector3 pos)
    {
        GameObject e = new GameObject("Enemy");
        e.tag = "Enemy";
        e.transform.position = pos;

        var sr = e.AddComponent<SpriteRenderer>();
        sr.sprite = CreateCircleSprite(Color.red, 32);
        sr.sortingOrder = 1;

        var rb = e.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        e.AddComponent<CircleCollider2D>();
        e.AddComponent<EnemyController>();
    }

    static void SetupGround()
    {
        GameObject ground = GameObject.Find("Ground");
        if (ground == null)
        {
            ground = new GameObject("Ground");
            var sr = ground.AddComponent<SpriteRenderer>();
            sr.sprite = CreateSquareSprite(new Color(0.2f, 0.2f, 0.2f), 1);
            sr.sortingOrder = 0;
            ground.transform.localScale = new Vector3(50f, 50f, 1f);
        }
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

    static Sprite CreateSquareSprite(Color color, int size)
    {
        Texture2D tex = new Texture2D(size, size);
        Color[] pixels = new Color[size * size];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = color;
        tex.SetPixels(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
}
#endif
