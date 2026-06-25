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
    public float value; // flat amount added per pick
}

public enum UpgradeType
{
    AttackDamage,
    AttackSpeed,
    MoveSpeed,
    MaxHealth
}
