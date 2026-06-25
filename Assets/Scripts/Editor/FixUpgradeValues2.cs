using UnityEngine;
using UnityEditor;

public class FixUpgradeValues2 : MonoBehaviour
{
    [MenuItem("Tools/Fix Upgrade Values v2")]
    public static void Fix()
    {
        var lum = FindObjectOfType<LevelUpManager>();
        if (lum == null) { Debug.LogError("[FixUpgradeValues2] LevelUpManager not found."); return; }

        foreach (var data in lum.allUpgrades)
        {
            if (data == null) continue;
            float oldVal = data.value;

            switch (data.upgradeType)
            {
                case UpgradeType.MoveSpeed:
                    data.value = 2f;
                    data.description = "+2 Move Speed";
                    break;
                case UpgradeType.AttackSpeed:
                    data.value = 2f;
                    data.description = "+2 Attacks per Second";
                    break;
                case UpgradeType.AttackDamage:
                    data.value = 2f;
                    data.description = "+2 Damage per Hit";
                    break;
            }

            EditorUtility.SetDirty(data);
            Debug.Log($"[FixUpgradeValues2] {data.upgradeName} ({data.upgradeType}): {oldVal} -> {data.value}");
        }

        AssetDatabase.SaveAssets();
        Debug.Log("[FixUpgradeValues2] Done.");
    }
}
