using UnityEngine;

/// <summary>
/// Bomb pickup — destroys all enemies currently on screen (within camera view + margin).
/// Visual: dark-red small circle.
/// </summary>
public class PickupBomb : PickupBase
{
    protected override void OnAwake()
    {
        GameObject visual = new GameObject("Visual");
        visual.transform.SetParent(transform, false);
        SpriteRenderer sr = visual.AddComponent<SpriteRenderer>();
        sr.sprite = CreateCircleSprite();
        sr.color = new Color(0.6f, 0.05f, 0.05f);
        sr.sortingOrder = 3;
        visual.transform.localScale = Vector3.one * 0.45f;
    }

    protected override void OnCollect()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            // Fallback: kill all enemies
            KillAll();
            return;
        }

        float margin = 3f;
        Vector3 min = cam.ViewportToWorldPoint(new Vector3(0, 0, 0));
        Vector3 max = cam.ViewportToWorldPoint(new Vector3(1, 1, 0));

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        int count = 0;
        foreach (var e in enemies)
        {
            Vector3 p = e.transform.position;
            if (p.x >= min.x - margin && p.x <= max.x + margin &&
                p.y >= min.y - margin && p.y <= max.y + margin)
            {
                // Trigger death normally so exp orbs drop
                EnemyHealth eh = e.GetComponent<EnemyHealth>();
                if (eh != null)
                    eh.TakeDamage(99999f);
                else
                    Destroy(e);
                count++;
            }
        }
        Debug.Log($"[Bomb] Killed {count} enemies on screen.");
    }

    void KillAll()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (var e in enemies)
        {
            EnemyHealth eh = e.GetComponent<EnemyHealth>();
            if (eh != null) eh.TakeDamage(99999f);
            else Destroy(e);
        }
    }

    static Sprite CreateCircleSprite()
    {
        int size = 64;
        Texture2D tex = new Texture2D(size, size);
        float r = size / 2f;
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float dx = x - r, dy = y - r;
            tex.SetPixel(x, y, Mathf.Sqrt(dx * dx + dy * dy) <= r - 1f ? Color.white : Color.clear);
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), Vector2.one * 0.5f, size);
    }
}
