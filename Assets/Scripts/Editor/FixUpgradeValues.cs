using UnityEngine;
using UnityEditor;

public class FixUpgradeValues : MonoBehaviour
{
    [MenuItem("Tools/Fix Upgrade Values")]
    public static void Fix()
    {
        var lum = FindObjectOfType<LevelUpManager>();
        if (lum == null) { Debug.LogError("[FixUpgradeValues] LevelUpManager not found in scene."); return; }

        if (lum.allUpgrades == null || lum.allUpgrades.Length == 0)
        {
            Debug.LogWarning("[FixUpgradeValues] allUpgrades is empty.");
            return;
        }

        foreach (var data in lum.allUpgrades)
        {
            if (data == null) continue;
            float oldVal = data.value;

            switch (data.upgradeType)
            {
                case UpgradeType.MoveSpeed:
                    data.value = 10f;
                    break;
                case UpgradeType.AttackSpeed:
                    data.value = 10f;
                    break;
                case UpgradeType.AttackDamage:
                    data.value = 2f;
                    break;
            }

            EditorUtility.SetDirty(data);
            Debug.Log($"[FixUpgradeValues] {data.upgradeName} ({data.upgradeType}): {oldVal} -> {data.value}");
        }

        AssetDatabase.SaveAssets();
        Debug.Log("[FixUpgradeValues] Done.");
    }
}
