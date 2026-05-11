using UnityEngine;

public class CuentaRegresiva : MonoBehaviour
{
    int numero = 20;
    void Start()
    {
        while (numero >= 0)
        {
            Debug.Log(numero);
            numero--;
        }
    }
    void Update()
    {

    }
}
