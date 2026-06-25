using UnityEngine;
using UnityEditor;

public class FixEnemyExpLink : MonoBehaviour
{
    [MenuItem("Tools/Fix Enemy ExpOrb Link")]
    public static void Fix()
    {
        var orbPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/ExpOrb.prefab");
        if (orbPrefab == null) { Debug.LogError("[FixEnemyExpLink] ExpOrb.prefab missing!"); return; }

        string[] enemyPaths = { "Assets/Prefabs/Enemy.prefab", "Assets/Prefabs/EnemyElite.prefab" };
        foreach (var path in enemyPaths)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) { Debug.LogWarning("[FixEnemyExpLink] " + path + " not found, skipping."); continue; }

            GameObject instance = PrefabUtility.LoadPrefabContents(path);
            var eh = instance.GetComponent<EnemyHealth>();
            if (eh != null)
            {
                bool wasNull = eh.expOrbPrefab == null;
                eh.expOrbPrefab = orbPrefab;
                PrefabUtility.SaveAsPrefabAsset(instance, path);
                Debug.Log("[FixEnemyExpLink] " + path + " expOrbPrefab was " + (wasNull ? "NULL -> fixed" : "already OK"));
            }
            PrefabUtility.UnloadPrefabContents(instance);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[FixEnemyExpLink] Done.");
    }
}
