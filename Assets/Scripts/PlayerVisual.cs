using UnityEngine;

/// <summary>
/// Rotates the player's body root to face the nearest enemy (reuses AutoShooter's target).
/// </summary>
public class PlayerVisual : MonoBehaviour
{
    public Transform bodyRoot;

    private AutoShooter shooter;

    void Awake()
    {
        shooter = GetComponent<AutoShooter>();
    }

    void Update()
    {
        if (bodyRoot == null || shooter == null) return;

        Transform target = shooter.NearestEnemy;
        if (target == null) return;

        Vector2 dir = (target.position - transform.position).normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        bodyRoot.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}
