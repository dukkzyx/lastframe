using UnityEngine;
using UnityEngine.SceneManagement;

public class CambioScripts : MonoBehaviour
{
    public MonoBehaviour scriptEscena1;
    public MonoBehaviour scriptEscena2;

    void Start()
    {
        string escena = SceneManager.GetActiveScene().name;

        if (escena == "SampleScene 1")
        {
            scriptEscena1.enabled = true;
            scriptEscena2.enabled = false;
        }
        else if (escena == "1vs1")
        {
            scriptEscena1.enabled = false;
            scriptEscena2.enabled = true;
        }
    }
}