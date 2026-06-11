using UnityEngine;

public class AutoShooter : MonoBehaviour
{
    [Header("Shooting")]
    public float fireInterval = 0.2f;
    [HideInInspector] public float damage = 10f; // runtime damage, modified by upgrades
    public float detectRange = 20f;
    public GameObject bulletPrefab;

    public Transform NearestEnemy { get; private set; }

    private float fireTimer;
    private float searchTimer;

    void Update()
    {
        searchTimer -= Time.deltaTime;
        if (searchTimer <= 0f)
        {
            searchTimer = 0.5f;
            FindNearestEnemy();
        }

        fireTimer -= Time.deltaTime;
        if (fireTimer <= 0f && NearestEnemy != null && bulletPrefab != null)
        {
            fireTimer = fireInterval;
            Shoot();
        }
    }

    void FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        float minDist = Mathf.Infinity;
        NearestEnemy = null;
        foreach (var e in enemies)
        {
            float d = Vector2.Distance(transform.position, e.transform.position);
            if (d < minDist && d <= detectRange)
            {
                minDist = d;
                NearestEnemy = e.transform;
            }
        }
    }

void Shoot()
    {
        if (NearestEnemy == null) return;
        Vector2 dir = (NearestEnemy.position - transform.position).normalized;
        GameObject go = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        Bullet b = go.GetComponent<Bullet>();
        if (b != null) b.Init(dir, damage);
    }


void Start()
    {
        if (bulletPrefab != null)
        {
            Bullet b = bulletPrefab.GetComponent<Bullet>();
            if (b != null) damage = b.damage;
        }
    }
}
