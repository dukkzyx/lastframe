using UnityEngine;

public class PhotoDisplay : MonoBehaviour
{
    public MeshRenderer meshRendererFrontal;
    public MeshRenderer meshRendererTrasero;
    public Animator animator;

    public void MostrarFoto(Texture2D foto)
    {
        Material nuevoMaterialFrontal = new Material(meshRendererFrontal.material);
        nuevoMaterialFrontal.SetTexture("_BaseMap", foto);
        meshRendererFrontal.material = nuevoMaterialFrontal;

        Material nuevoMaterialTrasero = new Material(meshRendererTrasero.material);
        nuevoMaterialTrasero.SetTexture("_BaseMap", foto);
        meshRendererTrasero.material = nuevoMaterialTrasero;

        animator.SetTrigger("Foto");
    }
}