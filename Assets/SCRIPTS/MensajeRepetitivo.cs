using UnityEngine;

public class MensajeRepetitivo : MonoBehaviour
{
    int mensaje = 0;
    void Start()
    {
        do
        {
            Debug.Log("jugador conectado");
            mensaje++;


        } while (mensaje < 5);
    }
    void Update()
    {

    }
}
