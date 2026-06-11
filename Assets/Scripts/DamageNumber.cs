using UnityEngine;

/// <summary>
/// Floats upward and fades out, displaying damage dealt.
/// Spawned programmatically — no prefab needed, uses TextMesh.
/// Scale is set to 0.8x the enemy's visual scale so numbers are smaller.
/// </summary>
public class DamageNumber : MonoBehaviour
{
    public float value;
    public float duration = 0.8f;
    public float riseSpeed = 1.5f;

    private TextMesh textMesh;
    private float timer;
    private Color startColor;

void Awake()
    {
        textMesh = gameObject.AddComponent<TextMesh>();
        textMesh.fontSize = 14;
        textMesh.fontStyle = FontStyle.Bold;
        textMesh.anchor = TextAnchor.MiddleCenter;
        textMesh.alignment = TextAlignment.Center;
        textMesh.color = Color.yellow;
        GetComponent<MeshRenderer>().sortingOrder = 10;
    }

    public void Init(float dmg, Color color, float enemyScale = 1f)
    {
        value = dmg;
        textMesh.text = dmg.ToString("0");
        textMesh.color = color;
        startColor = color;
        timer = duration;
        // Scale to 0.8x of the enemy's visual size
        float s = enemyScale * 0.8f;
        transform.localScale = new Vector3(s, s, s);
        // random horizontal drift
        float drift = Random.Range(-0.3f, 0.3f);
        transform.position += new Vector3(drift, 0.3f, 0f);
    }

    void Update()
    {
        timer -= Time.deltaTime;
        transform.position += Vector3.up * riseSpeed * Time.deltaTime;

        float alpha = Mathf.Clamp01(timer / duration);
        var c = startColor;
        c.a = alpha;
        textMesh.color = c;

        if (timer <= 0f)
            Destroy(gameObject);
    }

    /// <summary>
    /// Spawns a damage number. Pass the enemy's lossy scale X to size it correctly.
    /// </summary>
    public static void Spawn(Vector3 pos, float dmg, Color color, float enemyScale = 1f)
    {
        var go = new GameObject("DmgNum");
        go.transform.position = pos;
        var dn = go.AddComponent<DamageNumber>();
        dn.Init(dmg, color, enemyScale);
    }
}
