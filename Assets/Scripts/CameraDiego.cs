using UnityEngine;
using System.Collections;

public class CameraDiego : MonoBehaviour
{
    [Header("Flash Settings")]
    public Light flashLight;
    public float flashDuration = 0.3f;
    public float flashCooldown = 2f;
    public float flashRange = 15f;

    private bool canFlash = true;

    private void OnEnable()
    {
        canFlash = true;

        if (flashLight != null)
            flashLight.enabled = false;
    }

    public void TriggerFlash()
    {
        if (!canFlash || flashLight == null) return;
        StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        canFlash = false;

        flashLight.enabled = true;
        DetectFlashHit();

        yield return new WaitForSeconds(flashDuration);

        flashLight.enabled = false;

        yield return new WaitForSeconds(flashCooldown);

        canFlash = true;
    }

    void DetectFlashHit()
    {
        Debug.Log("FLASH ACTIVADO");

        Collider[] hits = Physics.OverlapSphere(
            flashLight.transform.position,
            flashRange
        );

        Debug.Log("Colliders detectados: " + hits.Length);

        foreach (Collider hit in hits)
        {
            DinosaurEnemy dino = hit.GetComponentInParent<DinosaurEnemy>();
            DinosaurEnemyMulti dinoMulti = hit.GetComponentInParent<DinosaurEnemyMulti>();

            if (dino == null && dinoMulti == null) continue;

            Vector3 dirToDino = (hit.transform.position - flashLight.transform.position).normalized;
            float angle = Vector3.Angle(flashLight.transform.forward, dirToDino);

            Debug.Log("Ángulo con " + hit.name + ": " + angle);

            if (angle <= flashLight.spotAngle * 0.5f)
            {
                Debug.Log("DINO ILUMINADO");

                if (dino != null)
                    dino.Frighten();

                if (dinoMulti != null)
                    dinoMulti.Frighten();
            }
        }
    }
}