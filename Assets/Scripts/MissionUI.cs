using UnityEngine;
using TMPro;

public class MissionUI : MonoBehaviour
{
    public TextMeshProUGUI textoMisiones;

    void Update()
    {
        textoMisiones.text = "";

        foreach (var m in MissionManager.instance.misionesActivas)
        {
            string estado = m.completada ? "✅" : "❌";

            textoMisiones.text +=
                estado + " " +
                m.data.missionName + " (" +
                m.progresoActual + "/" +
                m.data.cantidadNecesaria + ")\n";
        }
    }
}