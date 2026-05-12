using UnityEngine;
using Photon.Pun;
using Photon.Realtime;

public class Launcher : MonoBehaviourPunCallbacks
{
    void Start()
    {
        PhotonNetwork.ConnectUsingSettings();
        PhotonNetwork.ConnectToRegion("usw");
    }

    public override void OnConnectedToMaster()
    {
        Debug.Log("Conectado");

        PhotonNetwork.JoinRandomRoom();
    }

    public override void OnJoinRandomFailed(short returnCode, string message)
    {
        PhotonNetwork.CreateRoom(null, new RoomOptions { MaxPlayers = 4 });
    }

    public override void OnJoinedRoom()
    {
        Debug.Log("Entraste a una sala");

        GameObject player = PhotonNetwork.Instantiate(
            "Player",
            Vector3.zero,
            Quaternion.identity
        );

        Debug.Log("PLAYER CREADO: " + player.name);
        Debug.Log(
    "Jugadores en sala: " +
    PhotonNetwork.CurrentRoom.PlayerCount
);
    }
}