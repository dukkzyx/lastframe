using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class MissionManager : MonoBehaviour
{
    public static MissionManager instance;

    [Header("Misiones (Plantillas)")]
    public List<MissionData> misionesDisponibles;

    public List<Mission> misionesActivas = new List<Mission>();

    private int indiceMisionActual = 0;
    private bool cambiandoEscena = false;

    void Awake()
    {
        instance = this;

        IniciarPrimeraMision();
    }

    void IniciarPrimeraMision()
    {
        if (misionesDisponibles.Count == 0)
        {
            Debug.LogWarning("No hay misiones disponibles");
            return;
        }

        ActivarMision(indiceMisionActual);
    }

    void ActivarMision(int index)
    {
        Mission nueva = new Mission();
        nueva.data = misionesDisponibles[index];

        misionesActivas.Clear();
        misionesActivas.Add(nueva);

       
    }

    public void VerificarFoto(string nombreDino, string nombreParte)
    {
        if (misionesActivas.Count == 0) return;

        Mission m = misionesActivas[0];

        if (m.completada) return;

        m.Verificar(nombreDino, nombreParte);

        if (m.completada)
        {
            

            SiguienteMision();
        }
    }

    void SiguienteMision()
    {
        indiceMisionActual++;

        if (indiceMisionActual < misionesDisponibles.Count)
        {
            ActivarMision(indiceMisionActual);
        }
        else
        {
           

            if (!cambiandoEscena)
            {
                cambiandoEscena = true;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 2);
            }
        }
    }
}