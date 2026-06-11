using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;

public class PatchEnemyStats : MonoBehaviour
{
    [MenuItem("Tools/Patch Enemy Stats")]
    public static void Patch()
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemy.prefab");
        if (prefab == null) { Debug.LogError("Enemy prefab not found"); return; }
        var eh = prefab.GetComponent<EnemyHealth>();
        if (eh != null) { eh.maxHealth = 10f; EditorUtility.SetDirty(prefab); }
        AssetDatabase.SaveAssets();
        Debug.Log($"[PatchEnemyStats] EnemyHealth.maxHealth = {eh.maxHealth}");
    }
}
#endif
