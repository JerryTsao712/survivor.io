using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float maxHealth = 20f;
    public float expDrop = 10f;
    public GameObject expOrbPrefab;

    private float currentHealth;

    void Awake()
    {
        currentHealth = maxHealth;
    }

public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        DamageNumber.Spawn(transform.position, amount, Color.yellow, transform.lossyScale.x);
        if (currentHealth <= 0f)
            Die();
    }

    void Die()
    {
        if (expOrbPrefab != null)
        {
            var orb = Instantiate(expOrbPrefab, transform.position, Quaternion.identity);
            ExpOrb expOrb = orb.GetComponent<ExpOrb>();
            if (expOrb != null) expOrb.expValue = expDrop;
        }
        Destroy(gameObject);
    }
}
