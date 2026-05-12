using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class InicioPrincipio : MonoBehaviour
{
    public Image panelImage;
    public Image panelImage1;
    public TextMeshProUGUI textMeshProUGUI;
    [Header("Colores")]
    public Color colorClaro = new Color(1f, 1f, 1f, 1f);     // blanco
    public Color colorOscuro = new Color(0.6f, 0.6f, 0.6f, 1f); // gris claro

    [Header("Velocidad")]
    public float speed = 1.5f;

    private float t;

    void Update()
    {
        t += Time.deltaTime * speed;

        float lerp = (Mathf.Sin(t) + 1f) / 2f;
        textMeshProUGUI.color = Color.Lerp(colorOscuro, colorClaro, lerp);
        panelImage.color = Color.Lerp(colorOscuro, colorClaro, lerp);
        panelImage1.color = Color.Lerp(colorOscuro, colorClaro, lerp);
    }
}
