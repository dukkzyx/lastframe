using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerHealths : MonoBehaviour
{
    [Header("Vida")]
    public int maxHealth = 3;
    public int currentHealth;

    [SerializeField] private bool useSceneStartingHealthOverride = true;
    [SerializeField] private string sceneStartingHealthName = "SampleScene 1";
    [SerializeField] private int sceneStartingHealth = 1;

    [Header("UI")]
    public Image[] hearts;
    public Sprite fullHeart;
    public Sprite emptyHeart;

    [Header("Invencibilidad")]
    public float invincibilityTime = 1.5f;
    public float flashSpeed = 10f;

    [Header("Bluetooth")]
    public string damageCommand = "VIBRATE";
    public bool sendHapticOnDamage = true;

    [Header("Escenas")]
    [SerializeField] private string loseSceneName = "Pierde";

    private bool isInvincible = false;

    public Renderer playerRenderer;

    private DamageFeedbackUI damageFeedback;

    void Start()
    {
        currentHealth = GetInitialHealth();

        UpdateHealthUI();
        ConfigureDamageFeedback();
    }

    int GetInitialHealth()
    {
        if (
            useSceneStartingHealthOverride &&
            SceneManager.GetActiveScene().name ==
            sceneStartingHealthName
        )
        {
            return Mathf.Clamp(
                sceneStartingHealth,
                0,
                maxHealth
            );
        }

        return maxHealth;
    }

    void Update()
    {
        if (isInvincible && playerRenderer != null)
        {
            float lerp =
                Mathf.PingPong(
                    Time.time * flashSpeed,
                    1f
                );

            playerRenderer.enabled =
                lerp > 0.5f;
        }
    }

    public void TakeDamage(int damage)
    {
        if (isInvincible || currentHealth <= 0)
            return;

        currentHealth -= damage;

        if (currentHealth < 0)
            currentHealth = 0;

        UpdateHealthUI();
        ConfigureDamageFeedback();

        if (sendHapticOnDamage)
            Handheld.Vibrate();

        StartCoroutine(PantallaBlanca());
        StartCoroutine(InvincibilityCoroutine());

        if (currentHealth <= 0)
            Die();
    }

    IEnumerator PantallaBlanca()
    {
        Image flash =
            new GameObject("Flash")
            .AddComponent<Image>();

        flash.transform.SetParent(
            FindFirstObjectByType<Canvas>().transform,
            false
        );

        RectTransform rt =
            flash.GetComponent<RectTransform>();

        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        flash.color = Color.white;

        yield return new WaitForSeconds(1f);

        Destroy(flash.gameObject);
    }

    IEnumerator InvincibilityCoroutine()
    {
        isInvincible = true;

        yield return new WaitForSeconds(
            invincibilityTime
        );

        isInvincible = false;

        if (playerRenderer != null)
            playerRenderer.enabled = true;
    }

    void UpdateHealthUI()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].sprite =
                i < currentHealth
                ? fullHeart
                : emptyHeart;

            hearts[i].color =
                i < currentHealth
                ? Color.white
                : Color.gray;
        }
    }

    void ConfigureDamageFeedback()
    {
        if (damageFeedback == null)
            damageFeedback =
                GetComponent<DamageFeedbackUI>();

        if (damageFeedback == null)
            damageFeedback =
                gameObject.AddComponent<DamageFeedbackUI>();

        damageFeedback.Configure(
            hearts,
            currentHealth,
            maxHealth
        );
    }

    void Die()
    {
        if (
            !string.IsNullOrEmpty(
                loseSceneName
            ) &&
            Application.CanStreamedLevelBeLoaded(
                loseSceneName
            )
        )
        {
            SceneManager.LoadScene(
                loseSceneName
            );
            return;
        }

        SceneManager.LoadScene("Pierde");
    }
}