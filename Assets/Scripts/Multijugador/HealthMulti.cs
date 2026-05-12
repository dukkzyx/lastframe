using Photon.Pun;
using Photon.Realtime;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HealthMulti : MonoBehaviourPun
{
    [Header("Vida")]
    public int maxHealth = 3;
    public int currentHealth;

    [Header("UI")]
    public Image[] hearts;
    public Sprite fullHeart;
    public Sprite emptyHeart;

    [Header("Invencibilidad")]
    public float invincibilityTime = 1.5f;
    public float flashSpeed = 10f;

    [Header("Haptic")]
    public bool sendHapticOnDamage = true;

    private bool isInvincible = false;

    public Renderer playerRenderer;

    private DamageFeedbackUI damageFeedback;

    void Start()
    {
        currentHealth = maxHealth;

        if (!photonView.IsMine)
        {
            enabled = false;
            return;
        }

        UpdateHealthUI();
        ConfigureDamageFeedback();
    }

    [PunRPC]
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
        Image flash = new GameObject("Flash").AddComponent<Image>();
        flash.transform.SetParent(FindFirstObjectByType<Canvas>().transform, false);

        RectTransform rt = flash.GetComponent<RectTransform>();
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

        yield return new WaitForSeconds(invincibilityTime);

        isInvincible = false;

        if (playerRenderer != null)
            playerRenderer.enabled = true;
    }

    void Update()
    {
        if (isInvincible && playerRenderer != null)
        {
            float lerp =
                Mathf.PingPong(Time.time * flashSpeed, 1f);

            playerRenderer.enabled =
                lerp > 0.5f;
        }
    }

    [PunRPC]
    public void MostrarPerder()
    {
        if (photonView.IsMine)
        {
            SceneManager.LoadScene("Pierde");
        }
    }

    [PunRPC]
    void MostrarGanar()
    {
        SceneManager.LoadScene("Ganar");
    }

    void UpdateHealthUI()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].sprite = i < currentHealth ? fullHeart : emptyHeart;
            hearts[i].color = i < currentHealth ? Color.white : Color.black;
        }
    }

    void ConfigureDamageFeedback()
    {
        if (damageFeedback == null)
            damageFeedback = GetComponent<DamageFeedbackUI>();

        if (damageFeedback == null)
            damageFeedback = gameObject.AddComponent<DamageFeedbackUI>();

        damageFeedback.Configure(hearts, currentHealth, maxHealth);
    }

    void Die()
    {
        photonView.RPC("MostrarPerder", photonView.Owner);

        PhotonNetwork.LocalPlayer.TagObject = null;

        foreach (Player p in PhotonNetwork.PlayerList)
        {
            if (p != photonView.Owner)
            {
                photonView.RPC(
                    "MostrarGanar",
                    p
                );
            }
        }
    }
}