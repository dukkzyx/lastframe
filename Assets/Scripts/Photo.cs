using UnityEngine;
using UnityEngine.Serialization;

public class PhotoDisplay : MonoBehaviour
{
    [FormerlySerializedAs("meshRenderer")]
    public MeshRenderer meshRendererFrontal;
    public MeshRenderer meshRendererTrasero;
    public Animator animator;

    public void MostrarFoto(Texture2D foto)
    {
        MeshRenderer rendererObjetivo = meshRendererTrasero != null ? meshRendererTrasero : meshRendererFrontal;

        if (foto == null || rendererObjetivo == null) return;

        if (meshRendererFrontal != null && meshRendererFrontal != rendererObjetivo)
            meshRendererFrontal.enabled = false;

        Material nuevoMaterial = new Material(rendererObjetivo.material);
        nuevoMaterial.SetTexture("_BaseMap", foto);
        rendererObjetivo.material = nuevoMaterial;
        rendererObjetivo.enabled = true;

        if (animator != null)
            animator.SetTrigger("Foto");
    }
}
