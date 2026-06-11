using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
public class PatchBulletDamage
{
    [MenuItem("Tools/Patch Bullet Damage")]
    public static void Patch()
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Bullet.prefab");
        var bullet = prefab.GetComponent<Bullet>();
        bullet.damage = 100f;
        EditorUtility.SetDirty(prefab);
        AssetDatabase.SaveAssets();
        Debug.Log($"[PatchBulletDamage] damage = {bullet.damage}");
    }
}
#endif
