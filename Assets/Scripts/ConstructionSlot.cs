using UnityEngine;

public class ConstructionSlot : MonoBehaviour {

    private bool isOccupied = false;

    private void OnMouseDown()
    {
        if (!isOccupied)
        {
            TowerMenu.instance.ShowMenu(this, transform.position);
        }
    }

    public void Build(GameObject prefab)
    {
        // Instancia la torreta como hijo del slot para mantener orden
        Instantiate(prefab, transform.position, Quaternion.identity, transform);
        isOccupied = true;
    }

}
