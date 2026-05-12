using UnityEngine;

public class MirarObjetivo : MonoBehaviour
{
    public Transform objetivo;

    void Update()
    {
        transform.LookAt(objetivo);
    }
}