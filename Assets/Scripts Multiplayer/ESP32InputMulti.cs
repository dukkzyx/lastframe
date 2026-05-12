using UnityEngine;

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

    private void Update()
    {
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
}
