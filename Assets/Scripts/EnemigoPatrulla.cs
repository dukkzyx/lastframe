using UnityEngine;

public class EnemigoPatrulla : MonoBehaviour
{


    
    public Transform[] puntos;

    
    public float velocidad = 3f;
    public float distanciaMinima = 0.2f;

    
    public bool loop = true;          
    public bool pingPong = false;     

    
    public float tiempoEspera = 0f;

    private int indiceActual = 0;
    private bool avanzando = true;
    private float tiempoEsperaContador = 0f;

    void Update()
    {
        if (puntos.Length == 0) return;

        Transform destino = puntos[indiceActual];

        // Movimiento hacia el punto
        transform.position = Vector3.MoveTowards(
            transform.position,
            destino.position,
            velocidad * Time.deltaTime
        );

        // Rotación hacia el punto
        Vector3 direccion = (destino.position - transform.position).normalized;
        if (direccion != Vector3.zero)
        {
            Quaternion rotacion = Quaternion.LookRotation(direccion);
            transform.rotation = Quaternion.Slerp(
     transform.rotation,
     rotacion,
     5f * Time.deltaTime
 );

        }

        // Verificar si llegó
        if (Vector3.Distance(transform.position, destino.position) < distanciaMinima)
        {
            if (tiempoEsperaContador <= 0f)
            {
                tiempoEsperaContador = tiempoEspera;
                CambiarPunto();
            }
            else
            {
                tiempoEsperaContador -= Time.deltaTime;
            }
        }
    }

    void CambiarPunto()
    {
        if (pingPong)
        {
            if (avanzando)
            {
                indiceActual++;
                if (indiceActual >= puntos.Length - 1)
                    avanzando = false;
            }
            else
            {
                indiceActual--;
                if (indiceActual <= 0)
                    avanzando = true;
            }
        }
        else
        {
            indiceActual++;

            if (indiceActual >= puntos.Length)
            {
                if (loop)
                    indiceActual = 0;
                else
                    indiceActual = puntos.Length - 1;
            }

        }
    }
}
