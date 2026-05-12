using Unity.Netcode;
using UnityEngine;

public class SpawnRandom : NetworkBehaviour
{
    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            float x = Random.Range(-5f, 5f);
            float z = Random.Range(-5f, 5f);
            transform.position = new Vector3(x, 0, z);
        }
    }
}
