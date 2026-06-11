using UnityEngine;

/// <summary>
/// Health pack pickup — restores a percentage of max HP.
/// Visual: green small circle.
/// </summary>
public class PickupHealth : PickupBase
{
    [Tooltip("Fraction of maxHealth to restore (0.3 = 30%)")]
    public float healPercent = 0.3f;

    protected override void OnAwake()
    {
        GameObject visual = new GameObject("Visual");
        visual.transform.SetParent(transform, false);
        SpriteRenderer sr = visual.AddComponent<SpriteRenderer>();
        sr.sprite = CreateCircleSprite();
        sr.color = new Color(0.1f, 0.75f, 0.2f);
        sr.sortingOrder = 3;
        visual.transform.localScale = Vector3.one * 0.45f;
    }

    protected override void OnCollect()
    {
        if (playerController == null) return;
        float heal = playerController.maxHealth * healPercent;
        playerController.Heal(heal);
        Debug.Log($"[Health] Healed {heal:F0} HP.");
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
