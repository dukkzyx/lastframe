using UnityEngine;

[System.Serializable]
public class Mission
{
    public MissionData data;

    public int progresoActual = 0;
    public bool completada = false;

    public void Verificar(string nombreDino, string nombreParte)
    {
        if (completada) return;

        if (
    nombreDino.ToLower().Trim() ==
    data.dinosaurioObjetivo.ToLower().Trim()
    &&
    nombreParte.ToLower().Trim() ==
    data.parteObjetivo.ToLower().Trim()
)
        {
            progresoActual++;

            if (progresoActual >= data.cantidadNecesaria)
            {
                completada = true;
                Debug.Log("Misión completada: " + data.missionName);
            }
        }
    }
}