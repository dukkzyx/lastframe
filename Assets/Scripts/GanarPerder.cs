using UnityEngine;
using UnityEngine.SceneManagement;

public class GanarPerder : MonoBehaviour
{
    
    public void RegresarEscena()
    {
        SceneManager.LoadScene("Menu");
    }
   public void Coperativo()
    {
        SceneManager.LoadScene("SampleScene 1");
    }
    public void Pelea()
    {
        SceneManager.LoadScene("1vs1");
    }
    public void Offline()
    {
        SceneManager.LoadScene("SampleScene");
    }

}
