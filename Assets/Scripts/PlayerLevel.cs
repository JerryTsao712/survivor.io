using UnityEngine;

/// <summary>
/// Sits on the Player. Tracks EXP and level. Broadcasts OnLevelUp event.
/// </summary>
public class PlayerLevel : MonoBehaviour
{
    [Header("Pickup")]
    public float pickupRadius = 5f;

    [Header("Level")]
    [SerializeField] private int _level = 1;
    [SerializeField] private float _currentExp = 0f;
    [SerializeField] private float _expToNextLevel = 100f;

    public int level => _level;
    public float currentExp => _currentExp;
    public float expToNextLevel => _expToNextLevel;

    public event System.Action<int> OnLevelUp;

    void Update()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, pickupRadius);
        foreach (var col in hits)
        {
            ExpOrb orb = col.GetComponent<ExpOrb>();
            if (orb != null) orb.AttractTo(transform);
        }
    }

    public void AddExp(float amount)
    {
        _currentExp += amount;
        while (_currentExp >= _expToNextLevel)
        {
            _currentExp -= _expToNextLevel;
            _level++;
            _expToNextLevel = Mathf.Round(_expToNextLevel * 1.3f);
            Debug.Log($"[PlayerLevel] Level Up! Level {_level} | Next: {_expToNextLevel} EXP");
            OnLevelUp?.Invoke(_level);
        }
    }
}
