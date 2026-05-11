using UnityEngine;

public class PrimerMenu : MonoBehaviour
{
    int opcion;
    void Start()
    {
        do
        {
            Debug.Log("presiona 1 para salir");

        } while (opcion == 0);

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            Debug.Log("jugador salio del juego");
        }



    }

    void Update()
    {

    }
}
