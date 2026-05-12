using UnityEngine;
using TMPro;
using Photon.Pun;//Cosas de photon
public class MobileVRLikeCamera : MonoBehaviourPun
{
    [Header("VR Rotation")]
    public float smoothing = 25f;
    public bool lockRoll = true;

    [Header("Movement")]
    public float moveSpeed = 2f;

    [Tooltip("Cuántos grados debes mirar hacia arriba para caminar")]
    public float walkAngleThreshold = 20f;

    [Header("Animation")]
    public Animator playerAnimator;

    [Header("UI")]
    public TextMeshProUGUI gyroWarningText;

    private Gyroscope gyro;
    private bool gyroAvailable;
    private CharacterController controller;

    
    void Start()
    {

        if (!photonView.IsMine)
        {
            Camera cam = GetComponentInChildren<Camera>();

            if (cam != null)
                cam.enabled = false;

            AudioListener listener = GetComponentInChildren<AudioListener>();

            if (listener != null)
                listener.enabled = false;

            enabled = false;
            return;
        }
        // Forzar Landscape Left
        controller = GetComponentInParent<CharacterController>();
        Screen.orientation = ScreenOrientation.LandscapeLeft;

        gyroAvailable = SystemInfo.supportsGyroscope;

        if (gyroAvailable)
        {
            gyro = Input.gyro;
            gyro.enabled = true;
        }
        else
        {
            if (gyroWarningText != null)
                gyroWarningText.gameObject.SetActive(true);
        }

        Application.targetFrameRate = 60;

        if (gyroWarningText != null)
            gyroWarningText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!gyroAvailable) return;

        // ======================
        // ROTACIÓN VR
        // ======================

        Quaternion deviceRotation = gyro.attitude;

        // Convertir coordenadas (right-handed → left-handed)
        deviceRotation = new Quaternion(
            deviceRotation.x,
            deviceRotation.y,
            -deviceRotation.z,
            -deviceRotation.w
        );

        // Corrección específica para Landscape Left
        Quaternion correction = Quaternion.Euler(90f, 0f, 90f);
        deviceRotation = correction * deviceRotation;

        Vector3 euler = deviceRotation.eulerAngles;

        if (lockRoll)
        {
            deviceRotation = Quaternion.Euler(
                euler.x,
                euler.y,
                0f
            );
        }

        transform.localRotation = Quaternion.Slerp(
            transform.localRotation,
            deviceRotation,
            Time.deltaTime * smoothing
        );

        // ======================
        // DETECTAR ÁNGULO (Pitch)
        // ======================

        float pitch = euler.x;

        if (pitch > 180f)
            pitch -= 360f;

        bool isWalking = false;

        // ======================
        // MOVIMIENTO HACIA ADELANTE
        // Camina cuando mire hacia ARRIBA
        // ======================

        if (pitch > walkAngleThreshold)
        {
            Vector3 direction = transform.forward;
            direction.y = 0f;

            controller.Move(
                direction.normalized * moveSpeed * Time.deltaTime
            );

            isWalking = true;
        }

        // ======================
        // ANIMACIÓN
        // ======================

        if (playerAnimator != null)
        {
            playerAnimator.SetBool("IsRunning", isWalking);
        }
    }
}