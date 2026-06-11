using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Displays a health bar in the top-right corner of the screen.
/// fillImage and hpText are serialized so references survive Play Mode.
/// </summary>
public class HealthBarUI : MonoBehaviour
{
    [SerializeField] private Image fillImage;
    [SerializeField] private Text hpText;

    private PlayerController player;

    void Start()
    {
        player = FindObjectOfType<PlayerController>();
    }

    void Update()
    {
        if (player == null || fillImage == null) return;
        float pct = player.maxHealth > 0f ? player.currentHealth / player.maxHealth : 0f;
        fillImage.fillAmount = pct;
        if (hpText != null)
            hpText.text = $"{Mathf.CeilToInt(player.currentHealth)} / {Mathf.CeilToInt(player.maxHealth)}";
        fillImage.color = Color.Lerp(new Color(0.9f, 0.2f, 0.2f), new Color(0.2f, 0.85f, 0.3f), pct);
    }

    public void Setup(Image fill, Text text)
    {
        fillImage = fill;
        hpText = text;
    }
}
