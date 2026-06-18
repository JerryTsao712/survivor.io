using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Red Enemy")]
    public GameObject enemyPrefab;
    public float spawnInterval = 2f;
    public int baseCount = 3;

    [Header("Green Elite Enemy")]
    public GameObject elitePrefab;
    public float eliteSpawnInterval = 12f;
    public int eliteBaseCount = 1;

    public float spawnRadius = 12f;

    private Transform player;
    private float redTimer;
    private float greenTimer;

    void Start()
    {
        player = GameObject.FindWithTag("Player")?.transform;
        redTimer = 1f;
        greenTimer = eliteSpawnInterval;
    }

    void Update()
    {
        Vector2 origin = player != null ? (Vector2)player.position : Vector2.zero;

        redTimer -= Time.deltaTime;
        if (redTimer <= 0f)
        {
            redTimer = spawnInterval;
            int count = baseCount + Mathf.FloorToInt(Time.timeSinceLevelLoad / 15f);
            for (int i = 0; i < count; i++) SpawnAt(enemyPrefab, origin);
        }

        if (elitePrefab != null)
        {
            greenTimer -= Time.deltaTime;
            if (greenTimer <= 0f)
            {
                greenTimer = eliteSpawnInterval;
                int count = eliteBaseCount + Mathf.FloorToInt(Time.timeSinceLevelLoad / 60f);
                for (int i = 0; i < count; i++) SpawnAt(elitePrefab, origin);
            }
        }
    }

void SpawnAt(GameObject prefab, Vector2 origin)
    {
        // spawn inside map boundary (radius 80), on a ring just outside player view
        float mapRadius = 80f;
        float angle = Random.Range(0f, Mathf.PI * 2f);
        Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

        // try to spawn at spawnRadius from player, but clamp inside map
        Vector2 pos = origin + dir * spawnRadius;
        if (pos.magnitude > mapRadius - 1f)
            pos = dir * (mapRadius - 1f); // push to just inside border

        Instantiate(prefab, pos, Quaternion.identity);
    }
}
