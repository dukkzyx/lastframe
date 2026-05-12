using UnityEngine;

public class DisableMobileLogs : MonoBehaviour
{
    void Awake()
    {
#if UNITY_ANDROID || UNITY_IOS
        Debug.unityLogger.logEnabled = false;
#endif

        DontDestroyOnLoad(gameObject);
    }
}