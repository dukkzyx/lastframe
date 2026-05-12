using UnityEngine;

public class BluetoothManager : MonoBehaviour
{
    public static BluetoothManager Instance;

    [Header("Bluetooth")]
    public string deviceName = "ESP32_BT";

    private AndroidJavaObject bluetoothAdapter;
    private AndroidJavaObject bluetoothSocket;
    private AndroidJavaObject outputStream;

    private string uuid = "00001101-0000-1000-8000-00805F9B34FB";

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        ConnectToBluetooth();
    }

    public void ConnectToBluetooth()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            AndroidJavaClass bluetoothAdapterClass =
                new AndroidJavaClass("android.bluetooth.BluetoothAdapter");

            bluetoothAdapter =
                bluetoothAdapterClass.CallStatic<AndroidJavaObject>("getDefaultAdapter");

            AndroidJavaObject bondedDevices =
                bluetoothAdapter.Call<AndroidJavaObject>("getBondedDevices");

            AndroidJavaObject[] devices =
                bondedDevices.Call<AndroidJavaObject[]>("toArray");

            foreach (AndroidJavaObject device in devices)
            {
                string name = device.Call<string>("getName");

                if (name == deviceName)
                {
                    AndroidJavaClass uuidClass =
                        new AndroidJavaClass("java.util.UUID");

                    AndroidJavaObject uuidObj =
                        uuidClass.CallStatic<AndroidJavaObject>("fromString", uuid);

                    bluetoothSocket =
                        device.Call<AndroidJavaObject>(
                            "createRfcommSocketToServiceRecord",
                            uuidObj
                        );

                    bluetoothSocket.Call("connect");

                    outputStream =
                        bluetoothSocket.Call<AndroidJavaObject>("getOutputStream");

                    Debug.Log("Bluetooth conectado a " + deviceName);
                    return;
                }
            }

            Debug.LogError("No se encontró dispositivo Bluetooth: " + deviceName);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error Bluetooth: " + e.Message);
        }
#endif
    }

    public void SendMessage(string message)
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (outputStream == null) return;

        try
        {
            byte[] bytes = System.Text.Encoding.ASCII.GetBytes(message + "\n");
            outputStream.Call("write", bytes);
            outputStream.Call("flush");
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error enviando Bluetooth: " + e.Message);
        }
#endif
    }

    private void OnApplicationQuit()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (bluetoothSocket != null)
        {
            bluetoothSocket.Call("close");
        }
#endif
    }
}