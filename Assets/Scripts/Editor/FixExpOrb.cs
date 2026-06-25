using UnityEngine;
using UnityEditor;

public class FixExpOrb : MonoBehaviour
{
    [MenuItem("Tools/Fix ExpOrb Visual")]
    public static void Fix()
    {
        string prefabPath = "Assets/Prefabs/ExpOrb.prefab";
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (prefab == null) { Debug.LogError("[FixExpOrb] ExpOrb.prefab not found!"); return; }

        // Load via PrefabUtility editing context so changes persist
        GameObject instance = PrefabUtility.LoadPrefabContents(prefabPath);

        var sr = instance.GetComponent<SpriteRenderer>();
        if (sr == null) sr = instance.AddComponent<SpriteRenderer>();

        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/spr_orb.png");
        if (sprite == null) { Debug.LogError("[FixExpOrb] spr_orb.png sprite asset not found or not imported as Sprite!"); }
        sr.sprite = sprite;
        sr.sortingOrder = 3;

        var col = instance.GetComponent<CircleCollider2D>();
        if (col == null) col = instance.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.5f;

        if (instance.GetComponent<ExpOrb>() == null)
            instance.AddComponent<ExpOrb>();

        if (instance.GetComponent<OrbAnimator>() == null)
            instance.AddComponent<OrbAnimator>();

        // Ring child for shimmer (recreate if missing)
        Transform ring = instance.transform.Find("Ring");
        GameObject ringGO;
        if (ring == null)
        {
            ringGO = new GameObject("Ring");
            ringGO.transform.SetParent(instance.transform, false);
        }
        else
        {
            ringGO = ring.gameObject;
        }
        var ringSR = ringGO.GetComponent<SpriteRenderer>();
        if (ringSR == null) ringSR = ringGO.AddComponent<SpriteRenderer>();
        var ringSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/spr_orb_ring.png");
        ringSR.sprite = ringSprite;
        ringSR.sortingOrder = 2;
        ringGO.transform.localScale = Vector3.one * 2.8f;

        instance.transform.localScale = Vector3.one * 0.45f;

        PrefabUtility.SaveAsPrefabAsset(instance, prefabPath);
        PrefabUtility.UnloadPrefabContents(instance);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[FixExpOrb] Done! sprite=" + (sprite != null ? "OK" : "NULL") + " ring=" + (ringSprite != null ? "OK" : "NULL"));
    }
}
