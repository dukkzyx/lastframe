using System.Collections;
using UnityEngine;

public class CameraDiegoMulti : MonoBehaviour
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
        if (!canFlash || flashLight == null)
            return;

        StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        canFlash = false;

        flashLight.enabled = true;
        DetectFlashHit();

        yield return new WaitForSeconds(flashDuration);

        flashLight.enabled = false;

        yield return new WaitForSeconds(flashCooldown);

        canFlash = true;
    }

    private void DetectFlashHit()
    {
        Collider[] hits = Physics.OverlapSphere(flashLight.transform.position, flashRange);

        foreach (Collider hit in hits)
        {
            DinosaurEnemyMulti dino = hit.GetComponentInParent<DinosaurEnemyMulti>();

            if (dino == null)
                continue;

            Vector3 dirToDino = (hit.transform.position - flashLight.transform.position).normalized;
            float angle = Vector3.Angle(flashLight.transform.forward, dirToDino);

            if (angle <= flashLight.spotAngle * 0.5f)
            {
                dino.Frighten();
            }
        }
    }
}
