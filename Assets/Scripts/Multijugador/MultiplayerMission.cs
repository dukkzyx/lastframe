using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
public class MultiplayerMission : MonoBehaviourPun
{
    public static MultiplayerMission instance;

    [Header("Misiones (Plantillas)")]
    public List<MissionData> misionesDisponibles;

    public List<Mission> misionesActivas =
        new List<Mission>();

    private int indiceMisionActual = 0;

    private bool juegoTerminado = false;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        IniciarPrimeraMision();
    }

    void IniciarPrimeraMision()
    {
        if (misionesDisponibles == null)
        {
            Debug.LogError(
                "La lista de misiones es NULL"
            );

            return;
        }

        if (misionesDisponibles.Count == 0)
        {
            Debug.LogWarning(
                "No hay misiones disponibles"
            );

            return;
        }

        ActivarMision(indiceMisionActual);
    }

    void ActivarMision(int index)
    {
        Mission nueva = new Mission
        {
            data = misionesDisponibles[index]
        };

        if (nueva.data == null)
        {
            Debug.LogError("MissionData NULL");
            return;
        }

        misionesActivas.Clear();

        misionesActivas.Add(nueva);

        Debug.Log(
            "Misión actual: " +
            nueva.data.missionName
        );
    }

    public void VerificarFoto(
        string nombreDino,
        string nombreParte
    )
    {
        if (juegoTerminado)
            return;

        if (misionesActivas == null)
        {
            Debug.LogError(
                "misionesActivas es NULL"
            );

            return;
        }

        if (misionesActivas.Count == 0)
        {
            Debug.LogWarning(
                "No hay misiones activas"
            );

            return;
        }

        Mission m = misionesActivas[0];

        if (m == null)
        {
            Debug.LogError(
                "La misión activa es NULL"
            );

            return;
        }

        if (m.data == null)
        {
            Debug.LogError(
                "MissionData es NULL"
            );

            return;
        }

        if (m.completada)
            return;

        Debug.Log(
            "Verificando foto: " +
            nombreDino +
            " / " +
            nombreParte
        );

        m.Verificar(
            nombreDino,
            nombreParte
        );

        Debug.Log(
            "Progreso actual: " +
            m.progresoActual
        );

        if (m.completada)
        {
            Debug.Log(
                "Misión completada"
            );

            SiguienteMision();
        }
    }

    void SiguienteMision()
    {
        indiceMisionActual++;

        if (
            indiceMisionActual <
            misionesDisponibles.Count
        )
        {
            ActivarMision(
                indiceMisionActual
            );
        }
        else
        {
            juegoTerminado = true;

            Debug.Log(
                "Jugador terminó todas las misiones"
            );

            photonView.RPC(
                "JugadorGano",
                RpcTarget.All,
                PhotonNetwork.LocalPlayer.ActorNumber
            );
        }
    }

    [PunRPC]
    void JugadorGano(int ganadorID)
    {
        juegoTerminado = true;

        if (
            PhotonNetwork.LocalPlayer.ActorNumber
            == ganadorID
        )
        {
            Debug.Log("GANASTE");

            SceneManager.LoadScene(
                "Ganar"
            );
        }
        else
        {
            Debug.Log("PERDISTE");

            SceneManager.LoadScene(
                "Pierde"
            );
        }
    }
}