using UnityEngine;

public class CameraSelfieMode : MonoBehaviour
{
    public Transform cameraPivot;
    public Camera cam;

    [Header("Referencias")]
    public Album album; // referencia al álbum

    public float rotateSpeed = 8f;

    public float selfieFOV = 65f;
    public float normalFOV = 60f;
    public float liftAmount = 0.10f;
    public float wobbleAmount = 0.02f;
    public float wobbleSpeed = 3f;

    [Header("Two Finger Tap Settings")]
    public bool enableMouseTestToggle = true;

    private bool selfieMode = false;
    private bool twoFingerGestureActive = false;

    private Quaternion baseRotation;
    private Quaternion selfieRotation;
    private Quaternion targetRotation;

    private Vector3 basePos;
    private Vector3 targetPos;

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

    void Update()
    {
        DetectSelfieToggleInput();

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
            cameraPivot.localPosition += new Vector3(
                Mathf.Sin(Time.time * wobbleSpeed) * wobbleAmount,
                Mathf.Cos(Time.time * wobbleSpeed * 0.7f) * wobbleAmount,
                0f
            );
        }
    }

    void DetectSelfieToggleInput()
    {
        if (Input.touchCount >= 2)
        {
            Touch firstTouch = Input.GetTouch(0);
            Touch secondTouch = Input.GetTouch(1);

            bool beganThisFrame =
                firstTouch.phase == TouchPhase.Began ||
                secondTouch.phase == TouchPhase.Began;

            if (beganThisFrame && !twoFingerGestureActive)
            {
                if (album != null && album.albumRenderer.enabled)
                {
                    twoFingerGestureActive = true;
                    return;
                }

                twoFingerGestureActive = true;
                ToggleSelfie();
            }
        }
        else
        {
            twoFingerGestureActive = false;
        }

        // Prueba opcional en PC
        if (enableMouseTestToggle && Input.GetKeyDown(KeyCode.Y))
        {
            if (album != null && album.albumRenderer.enabled)
            {
                return;
            }

            ToggleSelfie();
        }
    }

    public void ToggleSelfie()
    {
        selfieMode = !selfieMode;

        if (selfieMode)
        {
            selfieRotation = baseRotation * Quaternion.Euler(0, 180, 0);
            targetRotation = selfieRotation;

            targetPos = basePos + new Vector3(0f, liftAmount, 1.5f);

            cam.fieldOfView = selfieFOV;
        }
        else
        {
            targetRotation = baseRotation;
            targetPos = basePos;

            cam.fieldOfView = normalFOV;
        }
    }
}
