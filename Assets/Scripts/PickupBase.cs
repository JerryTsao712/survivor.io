using UnityEngine;

/// <summary>
/// Base class for all pickups. Handles trigger collection and visual setup.
/// </summary>
[RequireComponent(typeof(CircleCollider2D))]
public abstract class PickupBase : MonoBehaviour
{
    protected Transform player;
    protected PlayerController playerController;
    protected PlayerLevel playerLevel;

    void Awake()
    {
        CircleCollider2D col = GetComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.35f;
        OnAwake();
    }

    void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null)
        {
            player = p.transform;
            playerController = p.GetComponent<PlayerController>();
            playerLevel = p.GetComponent<PlayerLevel>();
        }
    }

    protected virtual void OnAwake() { }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            OnCollect();
            Destroy(gameObject);
        }
    }

    protected abstract void OnCollect();
}
