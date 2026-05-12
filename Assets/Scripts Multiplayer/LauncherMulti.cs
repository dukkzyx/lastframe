using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class LauncherMulti : MonoBehaviourPunCallbacks
{
    [Header("Photon")]
    public string region = "usw";
    public byte maxPlayers = 4;

    [Header("Player")]
    public string playerPrefabName = "PlayerMulti";
    public Vector3 spawnPosition = Vector3.zero;

    private void Start()
    {
        PhotonNetwork.ConnectUsingSettings();
        PhotonNetwork.ConnectToRegion(region);
    }

    public override void OnConnectedToMaster()
    {
        Debug.Log("Conectado a Photon");
        PhotonNetwork.JoinRandomRoom();
    }

    public override void OnJoinRandomFailed(short returnCode, string message)
    {
        PhotonNetwork.CreateRoom(null, new RoomOptions { MaxPlayers = maxPlayers });
    }

    public override void OnJoinedRoom()
    {
        Debug.Log("Entraste a una sala");

        GameObject player = PhotonNetwork.Instantiate(
            playerPrefabName,
            spawnPosition,
            Quaternion.identity
        );

        Debug.Log("PLAYER CREADO: " + player.name);
        Debug.Log("Jugadores en sala: " + PhotonNetwork.CurrentRoom.PlayerCount);
    }
}
