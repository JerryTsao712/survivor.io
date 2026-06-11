using UnityEngine;

/// <summary>
/// Dropped by enemies on death. Floats toward player when in range, then grants EXP.
/// </summary>
public class ExpOrb : MonoBehaviour
{
    public float expValue = 10f;

    private Transform target;
    private bool attracted = false;
    public bool IsAttracted => attracted;
    private float lifetime = 15f;

    void Update()
    {
        lifetime -= Time.deltaTime;
        if (lifetime <= 0f) { Destroy(gameObject); return; }

        if (!attracted || target == null) return;

        transform.position = Vector2.MoveTowards(
            transform.position,
            target.position,
            12f * Time.deltaTime);

        if (Vector2.Distance(transform.position, target.position) < 0.15f)
            Collect();
    }

    public void AttractTo(Transform t)
    {
        target = t;
        attracted = true;
    }

    void Collect()
    {
        PlayerLevel pl = target.GetComponent<PlayerLevel>();
        if (pl != null) pl.AddExp(expValue);
        Destroy(gameObject);
    }
}
