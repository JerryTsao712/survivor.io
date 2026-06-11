using UnityEngine;

/// <summary>
/// Randomly spawns Magnet, Bomb, and Health pickups around the player.
/// Spawn rate is intentionally lower than elite enemies.
/// </summary>
public class PickupSpawner : MonoBehaviour
{
    [Header("Spawn Timing")]
    [Tooltip("Average seconds between any pickup spawn attempt")]
    public float spawnInterval = 20f;

    [Header("Spawn Weights (relative probability)")]
    public float magnetWeight = 1f;
    public float bombWeight = 3f;
    public float healthWeight = 1.5f;

    [Header("Spawn Geometry")]
    public float spawnRadius = 12f;
    public float minRadius = 6f;

    private Transform player;
    private float timer;

    void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null) player = p.transform;
        // Stagger first spawn so it doesn't fire immediately
        timer = spawnInterval * Random.Range(0.8f, 1.2f);
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer > 0f) return;
        timer = spawnInterval * Random.Range(0.8f, 1.2f);
        SpawnPickup();
    }

    void SpawnPickup()
    {
        Vector2 origin = player != null ? (Vector2)player.position : Vector2.zero;

        // Random point in annulus between minRadius and spawnRadius
        float angle = Random.Range(0f, Mathf.PI * 2f);
        float dist = Random.Range(minRadius, spawnRadius);
        Vector2 pos = origin + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * dist;

        // Weighted random pick
        float total = magnetWeight + bombWeight + healthWeight;
        float roll = Random.Range(0f, total);

        GameObject go = new GameObject();
        go.transform.position = pos;

        if (roll < magnetWeight)
        {
            go.name = "Pickup_Magnet";
            go.AddComponent<PickupMagnet>();
        }
        else if (roll < magnetWeight + bombWeight)
        {
            go.name = "Pickup_Bomb";
            go.AddComponent<PickupBomb>();
        }
        else
        {
            go.name = "Pickup_Health";
            go.AddComponent<PickupHealth>();
        }

        // Auto-destroy if never picked up
        Destroy(go, 30f);
    }
}
