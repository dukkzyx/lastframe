using UnityEngine;
using System.Collections;
using Photon.Pun;
using UnityEngine.SceneManagement;

public class PhotocamMulti : MonoBehaviourPun
{
    public Camera cam;
    public PhotoDisplay photoDisplay;
    public CameraDiego flash;
    public Album album;

    int width = Screen.width;
    int height = Screen.height;

    public float tiempo = 2.7f;
    public bool foton = true;

    [Header("Detección")]
    public float radioDeteccion = 2.5f;
    public float distanciaDeteccion = 100f;

    public AudioSource audioSource;

    private void Awake()
    {
        if (flash == null)
            flash = GetComponentInChildren<CameraDiego>(true);

        if (flash == null)
            flash = GetComponentInParent<CameraDiego>();
    }

    void Update()
    {
        if (!photonView.IsMine) return;

        if (Input.GetKeyDown(KeyCode.Q) && foton)
        {
            StartCoroutine(TomarFoto());
        }
    }

    public void TomarFotoBoton()
    {
        if (!photonView.IsMine) return;

        if (foton)
        {
            StartCoroutine(TomarFoto());
        }
    }

    IEnumerator TomarFoto()
    {
        if (audioSource != null)
            audioSource.Play();

        if (flash != null)
            flash.TriggerFlash();

        foton = false;

        yield return new WaitForEndOfFrame();

        RenderTexture rt =
            new RenderTexture(Screen.width, Screen.height, 24);

        cam.targetTexture = rt;

        Texture2D foto =
            new Texture2D(Screen.width, Screen.height);

        cam.Render();

        RenderTexture.active = rt;

        foto.ReadPixels(
            new Rect(0, 0, width, height),
            0,
            0
        );

        foto.Apply();

        cam.targetTexture = null;
        RenderTexture.active = null;

        Destroy(rt);

        if (photoDisplay != null)
            photoDisplay.MostrarFoto(foto);

        if (album != null)
            album.AddPhoto(foto);

        Ray ray =
            cam.ViewportPointToRay(
                new Vector3(0.5f, 0.5f, 0)
            );

        RaycastHit[] hits =
            Physics.SphereCastAll(
                ray,
                radioDeteccion,
                distanciaDeteccion
            );

        foreach (RaycastHit hit in hits)
        {
            HealthMulti jugador =
                hit.collider.GetComponentInParent<HealthMulti>();

            if (jugador != null)
            {
                if (jugador.photonView.IsMine)
                    continue;

                jugador.photonView.RPC(
                    "TakeDamage",
                    jugador.photonView.Owner,
                    1
                );

                Debug.Log("Foto conectada");

                // si le quedaba 1 vida, muere = tú ganas
                if (jugador.currentHealth <= 1)
                {
                    MostrarGanar();

                    jugador.photonView.RPC(
                        "MostrarPerder",
                        jugador.photonView.Owner
                    );
                }

                break;
            }

            ParteDino parte =
                hit.collider.GetComponentInParent<ParteDino>();

            if (parte != null)
            {
                MultiplayerMission.instance.VerificarFoto(
                    parte.dino.nombreDino,
                    parte.nombreParte
                );

                break;
            }
        }

        yield return new WaitForSeconds(tiempo);

        foton = true;
    }

    void MostrarGanar()
    {
        SceneManager.LoadScene("Ganar");
    }
}
