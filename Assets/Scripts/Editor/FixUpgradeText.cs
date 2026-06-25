using UnityEngine;
using UnityEditor;

public class FixUpgradeText : MonoBehaviour
{
    [MenuItem("Tools/Fix Upgrade Text")]
    public static void Fix()
    {
        var lum = FindObjectOfType<LevelUpManager>();
        if (lum == null) return;

        foreach (var data in lum.allUpgrades)
        {
            if (data == null) continue;
            switch (data.upgradeType)
            {
                case UpgradeType.MoveSpeed:
                    data.upgradeName = "💨 Move Speed";
                    data.description = "+10 Move Speed";
                    break;
                case UpgradeType.AttackSpeed:
                    data.upgradeName = "⚡ Attack Speed";
                    data.description = "+10 Attacks per Second";
                    break;
                case UpgradeType.AttackDamage:
                    data.upgradeName = "⚔ Attack Damage";
                    data.description = "+2 Damage per Hit";
                    break;
            }
            EditorUtility.SetDirty(data);
        }
        AssetDatabase.SaveAssets();
        Debug.Log("[FixUpgradeText] Done.");
    }
}
