using UnityEngine;

public class ContadorAscendente : MonoBehaviour
{
    int numero = 1;
    void Start()
    {
        while (numero < 11)
        {
            Debug.Log(numero);
            numero++;
        }
    }
    void Update()
    {

    }
}
