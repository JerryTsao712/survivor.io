using UnityEngine;

/// <summary>
/// Magnet pickup — attracts all existing ExpOrbs on the map to the player.
/// Visual: blue small circle.
/// </summary>
public class PickupMagnet : PickupBase
{
    protected override void OnAwake()
    {
        // Visual: blue circle
        GameObject visual = new GameObject("Visual");
        visual.transform.SetParent(transform, false);
        SpriteRenderer sr = visual.AddComponent<SpriteRenderer>();
        sr.sprite = CreateCircleSprite();
        sr.color = new Color(0.2f, 0.5f, 1f);
        sr.sortingOrder = 3;
        visual.transform.localScale = Vector3.one * 0.45f;
    }

    protected override void OnCollect()
    {
        ExpOrb[] orbs = Object.FindObjectsOfType<ExpOrb>();
        foreach (var orb in orbs)
            orb.AttractTo(player);
        Debug.Log($"[Magnet] Attracted {orbs.Length} orbs.");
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
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            tex.SetPixel(x, y, dist <= r - 1f ? Color.white : Color.clear);
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), Vector2.one * 0.5f, size);
    }
}
