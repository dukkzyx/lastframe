using TMPro;
using UnityEngine;

public class MissionUIMulti : MonoBehaviour
{
    public TextMeshProUGUI textoMisiones;

    void Update()
    {
        if (textoMisiones == null)
        {
            Debug.LogError(
                "TextoMisiones no asignado"
            );

            return;
        }

        if (MultiplayerMission.instance == null)
            return;

        textoMisiones.text = "";

        foreach (
            var m in MultiplayerMission.instance.misionesActivas
        )
        {
            if (m == null || m.data == null)
                continue;

            string estado =
                m.completada ? "✅" : "❌";

            textoMisiones.text +=
                estado + " " +
                m.data.missionName + " (" +
                m.progresoActual + "/" +
                m.data.cantidadNecesaria + ")\n";
        }
    }
}
