using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ESP32InputMulti : MonoBehaviour
{
    public Photocam photoCam;
    public CameraSelfieMode selfieMode;
    public CameraDiegoMulti flash;
    public Album album;

    [Header("Mapeo de Botones")]
    public int btnFoto = 0;
    public int btnSelfie = 1;
    public int btnFlash = 2;
    public int btnAlbum = 3;
    public int btnNext = 4;
    public int btnPrev = 5;
    public int btnDelete = 6;

    [Header("Gestos Movil")]
    public bool activarGestosMovil = true;
    public float tiempoMantener = 0.45f;
    public float distanciaSwipe = 90f;
    public float maxMovimientoTap = 35f;

    private bool touchActive;
    private bool longPressDone;
    private bool gestureConsumed;
    private bool startedOverUI;
    private bool twoFingerTouchActive;
    private int touchFingerId = -1;
    private float touchStartTime;
    private Vector2 touchStartPosition;

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        ResetTouchState();
        RebindReferences();
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ResetTouchState();
        RebindReferences();
    }

    private void RebindReferences()
    {
        if (photoCam == null)
            photoCam = FindFirstObjectByType<Photocam>();

        if (selfieMode == null)
            selfieMode = FindFirstObjectByType<CameraSelfieMode>();

        if (flash == null)
            flash = FindFirstObjectByType<CameraDiegoMulti>();

        if (album == null)
            album = FindFirstObjectByType<Album>();
    }

    private void Update()
    {
        RebindReferences();
        ProcesarGestosMovil();

        for (int i = 0; i < 20; i++)
        {
            if (Input.GetKeyDown((KeyCode)(KeyCode.JoystickButton0 + i)))
            {
                Debug.Log("Boton presionado: " + i);
            }
        }

        if (photoCam != null && Input.GetKey((KeyCode)(KeyCode.JoystickButton0 + btnFoto)))
            photoCam.TomarFotoBoton();

        if (selfieMode != null && Input.GetKeyDown((KeyCode)(KeyCode.JoystickButton0 + btnSelfie)))
            selfieMode.ToggleSelfie();

        if (flash != null && Input.GetKey((KeyCode)(KeyCode.JoystickButton0 + btnFlash)))
            flash.TriggerFlash();

        if (album != null && Input.GetKeyDown((KeyCode)(KeyCode.JoystickButton0 + btnAlbum)))
            album.AbrirCerrarAlbum();

        if (album != null && Input.GetKeyDown((KeyCode)(KeyCode.JoystickButton0 + btnNext)))
            album.SiguienteFoto();

        if (album != null && Input.GetKeyDown((KeyCode)(KeyCode.JoystickButton0 + btnPrev)))
            album.FotoAnterior();

        if (album != null && Input.GetKeyDown((KeyCode)(KeyCode.JoystickButton0 + btnDelete)))
            album.BorrarFoto();
    }

    private void ProcesarGestosMovil()
    {
        if (!activarGestosMovil)
            return;

        if (Input.touchCount == 0)
        {
            ResetTouchState();
            return;
        }

        if (Input.touchCount >= 2)
        {
            if (!twoFingerTouchActive)
            {
                twoFingerTouchActive = true;
                touchActive = false;
                gestureConsumed = true;
                touchFingerId = -1;

                Touch firstTouch = Input.GetTouch(0);
                Touch secondTouch = Input.GetTouch(1);
                bool startedOverAnyUI = TouchStartedOverInteractiveUI(firstTouch) || TouchStartedOverInteractiveUI(secondTouch);

                if (!startedOverAnyUI && selfieMode != null)
                    selfieMode.ToggleSelfie();
            }

            return;
        }

        twoFingerTouchActive = false;

        if (photoCam == null || flash == null || album == null) return;

        Touch touch = Input.GetTouch(0);

        if (touch.phase == TouchPhase.Began)
        {
            touchActive = true;
            longPressDone = false;
            gestureConsumed = false;
            touchFingerId = touch.fingerId;
            touchStartTime = Time.time;
            touchStartPosition = touch.position;
            startedOverUI = TouchStartedOverInteractiveUI(touch);
            return;
        }

        if (!touchActive || touch.fingerId != touchFingerId) return;

        Vector2 delta = touch.position - touchStartPosition;
        float movement = delta.magnitude;

        if (startedOverUI)
        {
            if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
            {
                touchActive = false;
                touchFingerId = -1;
            }

            return;
        }

        if (!gestureConsumed && movement >= distanciaSwipe)
        {
            gestureConsumed = true;

            if (Mathf.Abs(delta.y) > Mathf.Abs(delta.x))
            {
                if (delta.y > 0f)
                    album.AbrirAlbum();
                else
                    album.CerrarAlbum();
            }
            else if (album.EstaAbierto())
            {
                if (delta.x > 0f)
                    album.FotoAnterior();
                else
                    album.SiguienteFoto();
            }
        }

        if (!gestureConsumed && !longPressDone && movement <= maxMovimientoTap && Time.time - touchStartTime >= tiempoMantener)
        {
            longPressDone = true;
            gestureConsumed = true;

            if (album.EstaAbierto())
                album.BorrarFoto();
            else
                photoCam.TomarFotoBoton();
        }

        if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
        {
            if (!gestureConsumed && !longPressDone && !album.EstaAbierto() && movement <= maxMovimientoTap)
                flash.TriggerFlash();

            touchActive = false;
            touchFingerId = -1;
        }
    }

    private bool TouchStartedOverInteractiveUI(Touch touch)
    {
        if (EventSystem.current == null) return false;

        PointerEventData pointerData = new PointerEventData(EventSystem.current)
        {
            position = touch.position
        };

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerData, results);

        for (int i = 0; i < results.Count; i++)
        {
            GameObject hitObject = results[i].gameObject;
            if (hitObject.GetComponentInParent<Selectable>() != null)
                return true;
        }

        return false;
    }

    private void ResetTouchState()
    {
        touchActive = false;
        longPressDone = false;
        gestureConsumed = false;
        startedOverUI = false;
        twoFingerTouchActive = false;
        touchFingerId = -1;
    }
}
