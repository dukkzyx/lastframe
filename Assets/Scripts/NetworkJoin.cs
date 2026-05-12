using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using TMPro;
using System.Net;
using System.Net.Sockets;

public class NetworkUIWithCode : MonoBehaviour
{
    [Header("UI")]
    public GameObject uiRoot; // el Canvas
    public TMP_InputField codeInput;
    public TextMeshProUGUI infoText;

    public ushort port = 7777;
    private UnityTransport transport;

    void Awake()
    {
        transport = NetworkManager.Singleton.GetComponent<UnityTransport>();

        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
        NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnected;
    }

    void Start()
    {
        UpdateUI();
    }

    // ===== HOST =====
    public void StartHost()
    {
        string ip = GetLocalIPAddress();
        string code = ip.Split('.')[3];

        transport.SetConnectionData("0.0.0.0", port);
        NetworkManager.Singleton.StartHost();

        infoText.text = "HOST ACTIVO\nCódigo: " + code;
    }

    // ===== CLIENT =====
    public void JoinGame()
    {
        if (string.IsNullOrEmpty(codeInput.text))
        {
            infoText.text = "❌ Ingresa un código";
            return;
        }

        string fullIP = GetBaseNetwork() + codeInput.text;

        transport.SetConnectionData(fullIP, port);
        NetworkManager.Singleton.StartClient();

        infoText.text = "Conectando a " + fullIP;
    }

    // ===== CALLBACKS =====
    void OnClientConnected(ulong clientId)
    {
        UpdateUI();
    }

    void OnClientDisconnected(ulong clientId)
    {
        UpdateUI();
    }

    void UpdateUI()
    {
        bool connected =
            NetworkManager.Singleton.IsClient ||
            NetworkManager.Singleton.IsServer;

        uiRoot.SetActive(!connected);
    }

    // ===== HELPERS =====
    string GetLocalIPAddress()
    {
        foreach (var ip in Dns.GetHostEntry(Dns.GetHostName()).AddressList)
        {
            if (ip.AddressFamily == AddressFamily.InterNetwork)
                return ip.ToString();
        }
        return "127.0.0.1";
    }

    string GetBaseNetwork()
    {
        string ip = GetLocalIPAddress();
        string[] p = ip.Split('.');
        return p[0] + "." + p[1] + "." + p[2] + ".";
    }
}
