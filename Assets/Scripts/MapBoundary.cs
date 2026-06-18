using UnityEngine;

/// <summary>
/// Circular map boundary.
/// - Inside: color #3c3c3c
/// - Outside: color #2e6599
/// - Border ring: color #1c3f61
/// Player is pushed back inside. Enemies are destroyed if they stray too far.
/// </summary>
public class MapBoundary : MonoBehaviour
{
    public float radius = 80f;
    public float borderWidth = 1.5f;

    private Transform player;

    void Start()
    {
        player = GameObject.FindWithTag("Player")?.transform;
    }

    void FixedUpdate()
    {
        if (player == null) return;
        Vector2 pos = player.position;
        if (pos.magnitude > radius)
        {
            player.position = (Vector3)(pos.normalized * radius);
            var rb = player.GetComponent<Rigidbody2D>();
            if (rb != null) rb.velocity = Vector2.zero;
        }
    }
}
