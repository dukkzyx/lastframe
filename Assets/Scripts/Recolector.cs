using UnityEngine;
using TMPro;

public class Recolector : MonoBehaviour
{
    public int puntos = 0;
    public int monedas = 0;
    public TextMeshProUGUI textoMonedas;
    public TextMeshProUGUI textoPuntos;
    public Renderer esferaRenderer;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Moneda"))
        {
            monedas++;
            textoMonedas.text = "Monedas: " + monedas;
            
            other.gameObject.SetActive(false);

            if (monedas >= 2)
            {
                esferaRenderer.material.color = Color.red;
            }
        }

        if (other.CompareTag("Puntos"))
        {
            puntos++;
            textoPuntos.text = "Puntos: " + puntos;

            other.gameObject.SetActive(false);

            if (puntos >= 2)
            {
                esferaRenderer.material.color = Color.blue;
            }
        }
    }
}