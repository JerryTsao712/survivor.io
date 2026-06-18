using UnityEngine;

[ExecuteAlways]
public class MapRenderer : MonoBehaviour
{
    public float radius      = 80f;
    public float borderWidth = 1.5f;
    public int   segments    = 128;

    static readonly Color32 ColInside  = new Color32(0x27, 0x27, 0x27, 255);
    static readonly Color32 ColOutside = new Color32(0x2e, 0x65, 0x99, 255);
    static readonly Color32 ColBorder  = new Color32(0x1c, 0x3f, 0x61, 255);

    GameObject goOutside, goInside, goBorder;

    void OnEnable()   { Build(); }
    void OnValidate() { Build(); }

    public void Build()
    {
        EnsureChild(ref goOutside, "Map_Outside", -2f);
        EnsureChild(ref goInside,  "Map_Inside",  -1f);
        EnsureChild(ref goBorder,  "Map_Border",  -0.5f);

        BuildDisc(goOutside, radius * 3f, ColOutside);
        BuildDisc(goInside,  radius,      ColInside);
        BuildRing(goBorder,  radius, borderWidth, ColBorder);
    }

    void BuildDisc(GameObject go, float r, Color32 col)
    {
        int seg = segments;
        var mesh = new Mesh();
        mesh.name = go.name;

        var verts = new Vector3[seg + 1];
        var cols  = new Color32[seg + 1];
        var tris  = new int[seg * 3];

        verts[0] = Vector3.zero;
        cols[0]  = col;
        for (int i = 0; i < seg; i++)
        {
            float a = i / (float)seg * Mathf.PI * 2f;
            verts[i + 1] = new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0f);
            cols[i + 1]  = col;
            tris[i * 3]     = 0;
            tris[i * 3 + 1] = i + 1;
            tris[i * 3 + 2] = (i + 1) % seg + 1;
        }

        mesh.vertices  = verts;
        mesh.colors32  = cols;
        mesh.triangles = tris;
        mesh.RecalculateBounds();
        go.GetComponent<MeshFilter>().sharedMesh = mesh;
    }

    void BuildRing(GameObject go, float outerR, float width, Color32 col)
    {
        float innerR = outerR - width;
        int seg = segments;
        var mesh = new Mesh();
        mesh.name = go.name;

        var verts = new Vector3[seg * 2];
        var cols  = new Color32[seg * 2];
        var tris  = new int[seg * 6];

        for (int i = 0; i < seg; i++)
        {
            float a   = i / (float)seg * Mathf.PI * 2f;
            float cos = Mathf.Cos(a);
            float sin = Mathf.Sin(a);
            verts[i]       = new Vector3(cos * innerR, sin * innerR, 0f);
            verts[i + seg] = new Vector3(cos * outerR, sin * outerR, 0f);
            cols[i]        = col;
            cols[i + seg]  = col;

            int next = (i + 1) % seg;
            tris[i * 6]     = i;
            tris[i * 6 + 1] = i + seg;
            tris[i * 6 + 2] = next;
            tris[i * 6 + 3] = next;
            tris[i * 6 + 4] = i + seg;
            tris[i * 6 + 5] = next + seg;
        }

        mesh.vertices  = verts;
        mesh.colors32  = cols;
        mesh.triangles = tris;
        mesh.RecalculateBounds();
        go.GetComponent<MeshFilter>().sharedMesh = mesh;
    }

    void EnsureChild(ref GameObject go, string childName, float z)
    {
        if (go == null)
        {
            Transform t = transform.Find(childName);
            go = t != null ? t.gameObject : null;
        }
        if (go == null)
        {
            go = new GameObject(childName);
            go.transform.SetParent(transform, false);
        }
        go.transform.localPosition = new Vector3(0f, 0f, z);

        if (go.GetComponent<MeshFilter>() == null)
            go.AddComponent<MeshFilter>();

        var mr = go.GetComponent<MeshRenderer>();
        if (mr == null) mr = go.AddComponent<MeshRenderer>();

        if (mr.sharedMaterial == null || mr.sharedMaterial.name == "Default-Material")
        {
            var mat = new Material(Shader.Find("Sprites/Default"));
            mat.color = Color.white;
            mr.sharedMaterial = mat;
        }
    }
}
