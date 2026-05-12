using System.Collections;
using UnityEngine;

public class CambioModelo : MonoBehaviour
{
    public GameObject Cubo;
    public GameObject Cubo1;
    public GameObject Esfera;
    public GameObject Esfera1;

    private bool cambio = true;

    void Start()
    {
        StartCoroutine(CambioAutomatico());
    }

    IEnumerator CambioAutomatico()
    {
        while (true)
        {
            ActualizarModelo();
            yield return new WaitForSeconds(8);
            cambio = !cambio;
        }
    }

    public void CambioP() 
    {
        cambio = !cambio;
        ActualizarModelo();
    }

    void ActualizarModelo()
    {
        Cubo.SetActive(cambio);
        Cubo1.SetActive(cambio);
        Esfera.SetActive(!cambio);
        Esfera1.SetActive(!cambio);
    }
}