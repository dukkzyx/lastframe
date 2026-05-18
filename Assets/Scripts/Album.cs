using UnityEngine;
using System.Collections.Generic;
using TMPro;
using System.Collections;

public class Album : MonoBehaviour
{
    public MeshRenderer albumRenderer;
    public MeshRenderer marcoRenderer;
    public TextMeshProUGUI mensaje;

    public int maxPhotos = 10;

    private List<Texture2D> photos = new List<Texture2D>();
    private int viewIndex = 0;
    private bool abierto = false;

    // animación
    private Vector3 normalScale;
    private Vector3 smallScale;
    private Vector3 targetScale;

    
    float lastAlbumTime = 0f;
    float cooldown = 0.2f;

    void Start()
    {
        albumRenderer.material = new Material(albumRenderer.material);

        albumRenderer.enabled = false;
        marcoRenderer.enabled = false;

        normalScale = albumRenderer.transform.localScale;
        smallScale = normalScale * 0.85f;
        targetScale = normalScale;

        if (mensaje != null)
            mensaje.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!albumRenderer.enabled) return;

        albumRenderer.transform.localScale = Vector3.Lerp(
            albumRenderer.transform.localScale,
            targetScale,
            Time.deltaTime * 8f
        );
    }

    public bool EstaAbierto()
    {
        return abierto;
    }

    public void AbrirAlbum()
    {
        if (abierto) return;
        AbrirCerrarAlbum();
    }

    public void CerrarAlbum()
    {
        if (Time.time - lastAlbumTime < cooldown) return;
        lastAlbumTime = Time.time;

        abierto = false;

        albumRenderer.enabled = false;
        marcoRenderer.enabled = false;
    }
    public void AbrirCerrarAlbum()
    {
       
        if (Time.time - lastAlbumTime < cooldown) return;
        lastAlbumTime = Time.time;

        abierto = !abierto;

        albumRenderer.enabled = abierto;
        marcoRenderer.enabled = abierto;

        if (!abierto) return;

        if (photos.Count == 0)
        {
            Debug.Log("Álbum vacío");
            return;
        }

        viewIndex = Mathf.Clamp(viewIndex, 0, photos.Count - 1);
        MostrarFoto();
    }


    public void SiguienteFoto()
    {
        if (!abierto || photos.Count == 0) return;

        if (viewIndex >= photos.Count - 1)
        {
            Debug.Log("Última foto");
            return;
        }

        viewIndex++;
        MostrarFoto();
    }

    public void FotoAnterior()
    {
        if (!abierto || photos.Count == 0) return;

        if (viewIndex <= 0)
        {
            Debug.Log("Primera foto");
            return;
        }

        viewIndex--;
        MostrarFoto();
    }

    public void BorrarFoto()
    {
        
        if (Time.time - lastAlbumTime < cooldown) return;
        lastAlbumTime = Time.time;

        if (!abierto || photos.Count == 0) return;

        photos.RemoveAt(viewIndex);

        if (photos.Count == 0)
        {
            Debug.Log("Ya no hay fotos");
            viewIndex = 0;
            return;
        }

        if (viewIndex >= photos.Count)
            viewIndex = photos.Count - 1;

        MostrarFoto();
    }

    public void AddPhoto(Texture2D photo)
    {
        if (photos.Count >= maxPhotos)
        {
            if (mensaje != null)
                mensaje.gameObject.SetActive(true);
            return;
        }

        photos.Add(photo);

        if (mensaje != null)
            mensaje.gameObject.SetActive(false);

        Debug.Log("Foto agregada: " + photos.Count);
    }

    void MostrarFoto()
    {
        if (!abierto)
        {
            Debug.Log("Álbum cerrado");
            return;
        }

        if (photos == null || photos.Count == 0)
        {
            Debug.Log("No hay fotos para mostrar");
            return;
        }

        if (viewIndex < 0 || viewIndex >= photos.Count)
        {
            Debug.Log("Índice inválido: " + viewIndex);
            viewIndex = Mathf.Clamp(viewIndex, 0, photos.Count - 1);
        }

        albumRenderer.material.SetTexture("_BaseMap", photos[viewIndex]);

        StopAllCoroutines();
        StartCoroutine(PopAnim());
    }

    IEnumerator PopAnim()
    {
        targetScale = smallScale;
        yield return new WaitForSeconds(0.05f);
        targetScale = normalScale;
    }
}
