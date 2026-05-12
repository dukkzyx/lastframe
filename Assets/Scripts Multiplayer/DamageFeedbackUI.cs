using UnityEngine;
using UnityEngine.UI;

public class DamageFeedbackUI : MonoBehaviour
{
    [SerializeField] private float heartPulseScale = 1.18f;
    [SerializeField] private float heartPulseSpeed = 5f;
    [SerializeField] private float borderPulseSpeed = 4f;
    [SerializeField] private float borderMaxAlpha = 0.55f;
    [SerializeField] private float borderThickness = 42f;
    [SerializeField] private Color damageBorderColor = new Color(0.45f, 0f, 0f, 1f);

    private Image[] hearts;
    private Vector3[] originalHeartScales;
    private Image[] borderImages;
    private int currentHealth;
    private int maxHealth;

    public void Configure(Image[] healthHearts, int health, int max)
    {
        hearts = healthHearts;
        maxHealth = max;
        currentHealth = health;
        CacheHeartScales();
        EnsureDamageBorder();
        ApplyInstantState();
    }

    public void SetHealth(int health)
    {
        currentHealth = health;
        CacheHeartScales();
        ApplyInstantState();
    }

    private void Update()
    {
        bool damaged = currentHealth > 0 && currentHealth < maxHealth;
        PulseHeart(damaged);
        PulseBorder(damaged);
    }

    private void CacheHeartScales()
    {
        if (hearts == null)
            return;

        if (originalHeartScales != null && originalHeartScales.Length == hearts.Length)
            return;

        originalHeartScales = new Vector3[hearts.Length];

        for (int i = 0; i < hearts.Length; i++)
        {
            originalHeartScales[i] = hearts[i] != null ? hearts[i].rectTransform.localScale : Vector3.one;
        }
    }

    private void ApplyInstantState()
    {
        if (originalHeartScales != null && hearts != null)
        {
            for (int i = 0; i < hearts.Length; i++)
            {
                if (hearts[i] != null)
                    hearts[i].rectTransform.localScale = originalHeartScales[i];
            }
        }

        SetBorderAlpha(0f);
    }

    private void PulseHeart(bool damaged)
    {
        if (hearts == null || originalHeartScales == null)
            return;

        int activeHeartIndex = Mathf.Clamp(currentHealth - 1, 0, hearts.Length - 1);
        float pulse = 1f + (Mathf.Sin(Time.time * heartPulseSpeed) + 1f) * 0.5f * (heartPulseScale - 1f);

        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] == null)
                continue;

            hearts[i].rectTransform.localScale = damaged && i == activeHeartIndex
                ? originalHeartScales[i] * pulse
                : originalHeartScales[i];
        }
    }

    private void PulseBorder(bool damaged)
    {
        if (!damaged)
        {
            SetBorderAlpha(0f);
            return;
        }

        float pulse = (Mathf.Sin(Time.time * borderPulseSpeed) + 1f) * 0.5f;
        SetBorderAlpha(Mathf.Lerp(borderMaxAlpha * 0.35f, borderMaxAlpha, pulse));
    }

    private void EnsureDamageBorder()
    {
        if (borderImages != null && borderImages.Length > 0)
            return;

        Canvas canvas = GetComponentInChildren<Canvas>(true);

        if (canvas == null)
            canvas = GetComponentInParent<Canvas>(true);

        if (canvas == null)
            canvas = FindObjectOfType<Canvas>();

        if (canvas == null)
            return;

        Transform existing = canvas.transform.Find("DamageBorderFeedback");
        GameObject borderRoot = existing != null ? existing.gameObject : new GameObject("DamageBorderFeedback", typeof(RectTransform));
        borderRoot.transform.SetParent(canvas.transform, false);
        borderRoot.transform.SetAsLastSibling();

        RectTransform rootRect = borderRoot.GetComponent<RectTransform>();
        rootRect.anchorMin = Vector2.zero;
        rootRect.anchorMax = Vector2.one;
        rootRect.offsetMin = Vector2.zero;
        rootRect.offsetMax = Vector2.zero;

        borderImages = new Image[12];
        int index = 0;

        for (int layer = 0; layer < 3; layer++)
        {
            float thickness = borderThickness * (1f + layer * 0.65f);
            float alphaMultiplier = 1f / (layer + 1f);

            borderImages[index++] = CreateBorderImage(borderRoot.transform, "Top", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -thickness * 0.5f), new Vector2(0f, thickness), alphaMultiplier);
            borderImages[index++] = CreateBorderImage(borderRoot.transform, "Bottom", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, thickness * 0.5f), new Vector2(0f, thickness), alphaMultiplier);
            borderImages[index++] = CreateBorderImage(borderRoot.transform, "Left", new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(thickness * 0.5f, 0f), new Vector2(thickness, 0f), alphaMultiplier);
            borderImages[index++] = CreateBorderImage(borderRoot.transform, "Right", new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(-thickness * 0.5f, 0f), new Vector2(thickness, 0f), alphaMultiplier);
        }
    }

    private Image CreateBorderImage(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, Vector2 sizeDelta, float alphaMultiplier)
    {
        GameObject imageObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        imageObject.transform.SetParent(parent, false);

        RectTransform rect = imageObject.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = sizeDelta;

        Image image = imageObject.GetComponent<Image>();
        image.raycastTarget = false;
        image.color = new Color(damageBorderColor.r, damageBorderColor.g, damageBorderColor.b, 0f);
        image.canvasRenderer.SetAlpha(alphaMultiplier);
        return image;
    }

    private void SetBorderAlpha(float alpha)
    {
        if (borderImages == null)
            return;

        for (int i = 0; i < borderImages.Length; i++)
        {
            if (borderImages[i] == null)
                continue;

            float layerMultiplier = 1f / ((i / 4) + 1f);
            borderImages[i].color = new Color(damageBorderColor.r, damageBorderColor.g, damageBorderColor.b, alpha * layerMultiplier);
        }
    }
}
