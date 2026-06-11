using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;

public class PatchStats : MonoBehaviour
{
    [MenuItem("Tools/Patch Stats")]
    public static void Patch()
    {
        // Enemy prefab
        var enemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemy.prefab");
        if (enemyPrefab != null)
        {
            var eh = enemyPrefab.GetComponent<EnemyHealth>();
            if (eh != null) { eh.maxHealth = 30f; EditorUtility.SetDirty(enemyPrefab); }
        }

        // Bullet prefab
        var bulletPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Bullet.prefab");
        if (bulletPrefab != null)
        {
            var b = bulletPrefab.GetComponent<Bullet>();
            if (b != null) { b.damage = 10f; EditorUtility.SetDirty(bulletPrefab); }
        }

        AssetDatabase.SaveAssets();
        Debug.Log("[PatchStats] Enemy maxHealth=30, Bullet damage=10, fireInterval=0.2s already in script");
    }
}
#endif
