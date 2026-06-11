using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Stats")]
    public float moveSpeed = 2.5f;
    public float damage = 10f;
    public float damageCooldown = 1f;

    private Transform player;
    private Rigidbody2D rb;
    private float damageTimer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null) player = p.transform;
    }

    void FixedUpdate()
    {
        if (player == null) return;
        Vector2 dir = ((Vector2)player.position - rb.position).normalized;
        rb.MovePosition(rb.position + dir * moveSpeed * Time.fixedDeltaTime);
    }

    void Update()
    {
        if (damageTimer > 0f) damageTimer -= Time.deltaTime;
    }

    void OnCollisionStay2D(Collision2D col)
    {
        if (damageTimer > 0f) return;
        PlayerController pc = col.gameObject.GetComponent<PlayerController>();
        if (pc != null)
        {
            pc.TakeDamage(damage);
            damageTimer = damageCooldown;
        }
    }
}
