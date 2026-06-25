using UnityEngine;

/// <summary>
/// Keeps the minimap camera centered on the player (X/Y only, fixed height),
/// looking straight down at the 2D scene.
/// </summary>
public class MinimapFollow : MonoBehaviour
{
    private Transform player;

    void Start()
    {
        player = GameObject.FindWithTag("Player")?.transform;
    }

    void LateUpdate()
    {
        if (player == null) return;
        Vector3 p = transform.position;
        p.x = player.position.x;
        p.y = player.position.y;
        transform.position = p;
    }
}
