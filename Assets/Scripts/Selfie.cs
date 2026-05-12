using UnityEngine;

public class CameraSelfieMode : MonoBehaviour
{
    public Transform cameraPivot;
    public Camera cam;
    public Album album;
    public float rotateSpeed = 8f;

    public float selfieFOV = 65f;
    public float normalFOV = 60f;
    public float selfieZoom = 0.15f;
    public float liftAmount = 0.10f;
    public float wobbleAmount = 0.02f;
    public float wobbleSpeed = 3f;

    private bool selfieMode = false;

    private Quaternion baseRotation;
    private Quaternion selfieRotation;
    private Quaternion targetRotation;

    private Vector3 basePos;
    private Vector3 targetPos;

    public Light flashLight;

    
    float lastSelfieTime = 0f;
    float cooldown = 0.4f;

    void Start()
    {
        if (cameraPivot == null)
            cameraPivot = transform;

        if (cam == null)
            cam = Camera.main;

        baseRotation = cameraPivot.localRotation;
        basePos = cameraPivot.localPosition;

        targetRotation = baseRotation;
        targetPos = basePos;
    }

    public void ToggleSelfie()
    {
        
        if (Time.time - lastSelfieTime < cooldown) return;
        lastSelfieTime = Time.time;

        selfieMode = !selfieMode;

        if (selfieMode)
        {
            album.CerrarAlbum();
            selfieRotation = baseRotation * Quaternion.Euler(0, 180, 0);
            targetRotation = selfieRotation;

            targetPos = basePos + new Vector3(0f, liftAmount, 0.3f);

            cam.fieldOfView = selfieFOV;
            flashLight.intensity = 20;
        }
        else
        {
            flashLight.intensity = 5000;

            targetRotation = baseRotation;
            targetPos = basePos;

            cam.fieldOfView = normalFOV;
        }
    }

    void Update()
    {
        cameraPivot.localRotation = Quaternion.Slerp(
            cameraPivot.localRotation,
            targetRotation,
            Time.deltaTime * rotateSpeed
        );

        cameraPivot.localPosition = Vector3.Lerp(
            cameraPivot.localPosition,
            targetPos,
            Time.deltaTime * rotateSpeed
        );

        if (selfieMode)
        {
            album.CerrarAlbum();
            cameraPivot.localPosition += new Vector3(
                Mathf.Sin(Time.time * wobbleSpeed) * wobbleAmount,
                Mathf.Cos(Time.time * wobbleSpeed * 0.7f) * wobbleAmount,
                0f
            );
        }
    }
}