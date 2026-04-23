using UnityEngine;

public class TowerMenu : MonoBehaviour {

    public static TowerMenu instance;
    private ConstructionSlot currentSlot;

    [Header("Ajustes de Torretas")]
    public GameObject[] towerPrefabs;
    public int[] costs = { 20, 50, 100 };

    void Awake() { 
        instance = this; 
        gameObject.SetActive(false);
    }

    public void ShowMenu(ConstructionSlot slot, Vector3 worldPos)
    {
        currentSlot = slot;
        gameObject.SetActive(true);
        // Posiciona el menú donde hiciste clic
        transform.position = Camera.main.WorldToScreenPoint(worldPos);
    }

    void Update()
    {
        // Teclas 1, 2, 3 como atajos
        if (Input.GetKeyDown(KeyCode.Alpha1)) SelectTower(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SelectTower(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SelectTower(2);

        if (Input.GetKeyDown(KeyCode.Escape)) Close();
    }

    public void SelectTower(int index)
    {
        if (GameController.instance.PuedeComprar(costs[index]))
        {
            GameController.instance.ModificarDinero(-costs[index]);
            currentSlot.Build(towerPrefabs[index]);
            Close();
        }
        else { Debug.Log("Sin dinero"); }
    }

    public void Close() { gameObject.SetActive(false); }

}
