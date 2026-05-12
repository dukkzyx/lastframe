using UnityEngine;

using UnityEngine;
using System.Collections;

public class Photocam : MonoBehaviour
{
    public Camera cam;
    public PhotoDisplay photoDisplay;
    
    public Album album;
    
    int width = Screen.width;
    int height = Screen.height;

    public float tiempo = 2.7f;
    public bool foton = true;

    [Header("Detección de Foto")]
    public float radioDeteccion = 2.5f;
    public float distanciaDeteccion = 100f;
    public AudioSource audioSource;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q) && foton)
        {
            StartCoroutine(TomarFoto());
        }
    }

    public void TomarFotoBoton()
    {
        if (foton)
        {
            StartCoroutine(TomarFoto());
        }
    }

    IEnumerator TomarFoto()
    {
        audioSource.Play();
        foton = false;

        yield return new WaitForEndOfFrame();


        RenderTexture rt = new RenderTexture(Screen.width, Screen.height, 24);
        cam.targetTexture = rt;

        
        Texture2D foto = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
        cam.Render();

        RenderTexture.active = rt;
        foto.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        foto.Apply();

        cam.targetTexture = null;
        RenderTexture.active = null;
        Destroy(rt);

        photoDisplay.MostrarFoto(foto);
        
        album.AddPhoto(foto);

        
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit[] hits = Physics.SphereCastAll(ray, radioDeteccion, distanciaDeteccion);

        Debug.DrawRay(ray.origin, ray.direction * distanciaDeteccion, Color.red, 2f);

        foreach (RaycastHit hit in hits)
        {
            ParteDino parte = hit.collider.GetComponentInParent<ParteDino>();

            if (parte != null)
            {
                Debug.Log("Foto detectó: " + parte.nombreParte);

                MissionManager.instance.VerificarFoto(
                    parte.dino.nombreDino,
                    parte.nombreParte
                );

                break; // Solo contar la primera parte encontrada
            }
        }
        
        yield return new WaitForSeconds(tiempo);
        foton = true;
    }
}



