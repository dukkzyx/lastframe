using System.Collections;
using Photon.Pun;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(PhotonView))]
public class PlayerHealthMulti : MonoBehaviourPun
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
    [SerializeField] private bool showEmptyHearts = true;

    [Header("Invencibilidad")]
    public float invincibilityTime = 1.5f;
    public float flashSpeed = 10f;

    [Header("Bluetooth")]
    public string damageCommand = "VIBRATE";
    public bool sendHapticOnDamage = true;

    [Header("Multiplayer")]
    public string loseSceneName = "Pierde";
    public string winSceneName = "Ganar";
    [SerializeField] private bool debugDamageLogs = true;

    public Renderer playerRenderer;

    private bool isInvincible;
    private bool isDead;
    private bool healthInitialized;
    private DamageFeedbackUI damageFeedback;

    public bool IsAlive => !isDead && currentHealth > 0;

    private void Awake()
    {
        InitializeHealth();
    }

    private void Start()
    {
        InitializeHealth();

        if (photonView.IsMine)
        {
            UpdateHealthUI();
            ConfigureDamageFeedback();
        }
    }

    private void InitializeHealth()
    {
        if (healthInitialized)
            return;

        currentHealth = GetInitialHealth();
        isDead = false;
        healthInitialized = true;
    }

    private int GetInitialHealth()
    {
        if (useSceneStartingHealthOverride && SceneManager.GetActiveScene().name == sceneStartingHealthName)
            return Mathf.Clamp(sceneStartingHealth, 0, maxHealth);

        return maxHealth;
    }

    public void SetStartingHealthForScene(int startingHealth)
    {
        healthInitialized = true;
        currentHealth = Mathf.Clamp(startingHealth, 0, maxHealth);
        isDead = currentHealth <= 0;
        isInvincible = false;

        UpdateHealthUI();
        ConfigureDamageFeedback();
        SyncHealthState();
    }

    private void Update()
    {
        if (!photonView.IsMine)
            return;

        if (isInvincible && playerRenderer != null)
        {
            float lerp = Mathf.PingPong(Time.time * flashSpeed, 1f);
            playerRenderer.enabled = lerp > 0.5f;
        }
    }

    public void RequestDamage(int damage)
    {
        if (debugDamageLogs)
            Debug.Log($"RequestDamage -> target={name}, damage={damage}, owner={photonView.Owner}, isMine={photonView.IsMine}");

        ReceiveDamageFromEnemy(damage);
    }

    public void TakeDamage(int damage)
    {
        ReceiveDamageFromEnemy(damage);
    }

    public void ForceDamageFromDinosaur(int damage)
    {
        if (debugDamageLogs)
            Debug.Log($"ForceDamageFromDinosaur -> target={name}, damage={damage}, health={currentHealth}");

        if (PhotonNetwork.InRoom && !photonView.IsMine)
        {
            photonView.RPC(nameof(TakeDamageFromEnemyRpc), RpcTarget.All, damage);
            return;
        }

        TakeDamageLocal(damage);
    }

    public void ReceiveDamageFromEnemy(int damage)
    {
        if (debugDamageLogs)
            Debug.Log($"ReceiveDamageFromEnemy -> target={name}, damage={damage}, inRoom={PhotonNetwork.InRoom}, isMine={photonView.IsMine}, owner={photonView.Owner}");

        if (!PhotonNetwork.InRoom || photonView.IsMine)
        {
            TakeDamageLocal(damage);
            return;
        }

        photonView.RPC(nameof(TakeDamageFromEnemyRpc), RpcTarget.All, damage);
    }

    [PunRPC]
    private void TakeDamageFromEnemyRpc(int damage)
    {
        if (debugDamageLogs)
            Debug.Log($"TakeDamageFromEnemyRpc -> target={name}, damage={damage}, isMine={photonView.IsMine}");

        if (!photonView.IsMine)
            return;

        TakeDamageLocal(damage);
    }

    private void TakeDamageLocal(int damage)
    {
        if (isInvincible || isDead || currentHealth <= 0)
        {
            if (debugDamageLogs)
                Debug.Log($"Damage blocked -> target={name}, invincible={isInvincible}, dead={isDead}, health={currentHealth}");

            return;
        }

        int previousHealth = currentHealth;
        currentHealth -= damage;

        if (currentHealth < 0)
            currentHealth = 0;

        if (debugDamageLogs)
            Debug.Log($"TakeDamageLocal -> target={name}, health={previousHealth}->{currentHealth}, heartsAssigned={(hearts != null ? hearts.Length : 0)}");

        UpdateHealthUI();
        ConfigureDamageFeedback();
        TriggerHaptic();

        if (currentHealth <= 0)
        {
            isDead = true;
            SyncHealthState();
            Die();
            return;
        }

        SyncHealthState();
        StartCoroutine(InvincibilityCoroutine());
    }

    private void SyncHealthState()
    {
        if (PhotonNetwork.InRoom)
        {
            photonView.RPC(nameof(SyncHealthStateRpc), RpcTarget.Others, currentHealth, isDead);
        }
    }

    [PunRPC]
    private void SyncHealthStateRpc(int syncedHealth, bool syncedIsDead)
    {
        if (photonView.IsMine)
            return;

        currentHealth = syncedHealth;
        isDead = syncedIsDead;
    }

    private IEnumerator InvincibilityCoroutine()
    {
        isInvincible = true;

        yield return new WaitForSeconds(invincibilityTime);

        isInvincible = false;

        if (playerRenderer != null)
            playerRenderer.enabled = true;
    }

    private void UpdateHealthUI()
    {
        if (hearts == null)
            return;

        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] == null)
                continue;

            bool isFull = i < currentHealth;
            hearts[i].enabled = isFull || showEmptyHearts;

            if (isFull)
            {
                hearts[i].sprite = fullHeart;
                hearts[i].color = Color.white;
                continue;
            }

            if (showEmptyHearts)
            {
                hearts[i].sprite = emptyHeart;
                hearts[i].color = Color.gray;
            }
        }
    }

    private void ConfigureDamageFeedback()
    {
        if (hearts == null)
            return;

        if (damageFeedback == null)
            damageFeedback = GetComponent<DamageFeedbackUI>();

        if (damageFeedback == null)
            damageFeedback = gameObject.AddComponent<DamageFeedbackUI>();

        damageFeedback.Configure(hearts, currentHealth, maxHealth);
    }

    private void TriggerHaptic()
    {
        if (!sendHapticOnDamage)
            return;

        Handheld.Vibrate();

        if (BluetoothManager.Instance != null && !string.IsNullOrEmpty(damageCommand))
        {
            BluetoothManager.Instance.SendMessage(damageCommand);
        }
    }

    private void Die()
    {
        isDead = true;

        if (playerRenderer != null)
            playerRenderer.enabled = true;

        if (PhotonNetwork.InRoom && photonView.IsMine)
        {
            photonView.RPC(nameof(LoadWinForAlivePlayersRpc), RpcTarget.Others);
        }

        if ((!PhotonNetwork.InRoom || photonView.IsMine) && !string.IsNullOrEmpty(loseSceneName))
        {
            SceneManager.LoadScene(loseSceneName);
        }
    }

    [PunRPC]
    private void LoadWinForAlivePlayersRpc()
    {
        if (!IsLocalPlayerAlive())
            return;

        if (!string.IsNullOrEmpty(winSceneName))
        {
            SceneManager.LoadScene(winSceneName);
        }
    }

    private bool IsLocalPlayerAlive()
    {
        PlayerHealthMulti[] healthComponents = FindObjectsOfType<PlayerHealthMulti>(true);

        foreach (PlayerHealthMulti health in healthComponents)
        {
            if (health != null && health.photonView != null && health.photonView.IsMine)
                return health.IsAlive;
        }

        return false;
    }
}
