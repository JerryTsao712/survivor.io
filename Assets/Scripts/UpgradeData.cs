using UnityEngine;

/// <summary>
/// ScriptableObject that defines a single level-up upgrade option.
/// </summary>
[CreateAssetMenu(fileName = "NewUpgrade", menuName = "Survivor/Upgrade")]
public class UpgradeData : ScriptableObject
{
    public string upgradeName;
    [TextArea] public string description;
    public UpgradeType upgradeType;
    public float value; // e.g. 0.1 = +10%
}

public enum UpgradeType
{
    AttackDamage,   // +10% attack damage
    AttackSpeed,    // +10% attack speed
    MoveSpeed       // +20% move speed
}
