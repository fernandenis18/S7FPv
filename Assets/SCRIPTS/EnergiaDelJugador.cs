using UnityEngine;

public class EnergiaDelJugador : MonoBehaviour
{
    int energia = 100;
    void Start()
    {
        while (energia > 0)
        {
            Debug.Log("EnergiaDeljugador" + energia);
            energia -= 10;
        }
        Debug.Log("energia agotada:0");
    }
    void Update()
    {

    }
}