using TMPro;
using UnityEngine;

public class GameController : MonoBehaviour {

    public static GameController instance;

    [Header("Economía")]
    [SerializeField] int dinero = 100;
    [SerializeField] TextMeshProUGUI textoDinero; 

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        ActualizarInterfaz();
    }

    public void ModificarDinero(int cantidad)
    {
        dinero += cantidad;
        ActualizarInterfaz();
    }


    public bool PuedeComprar(int costo)
    {
        return dinero >= costo;
    }

    void ActualizarInterfaz()
    {
        if (textoDinero != null)
        {
            textoDinero.text = "Dinero:$" + dinero;
        }
    }
}
