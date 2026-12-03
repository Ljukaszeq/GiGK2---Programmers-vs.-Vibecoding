using UnityEngine;

public class BuildSlot : MonoBehaviour
{
    private GameObject towerOnSlot;
    public int towerCost = 100; // Koszt można też przenieść do prefabu wieży, ale na razie zostanie tu

    void OnMouseDown()
    {
        if (towerOnSlot != null)
            return;

        // Sprawdzamy, czy gracz wybrał jakąś wieżę do postawienia
        GameObject towerToBuild = BuildManager.Instance.GetTowerToBuild();
        if (towerToBuild == null)
            return;

        if (GameManager.Instance != null && GameManager.Instance.SpendMoney(towerCost))
        {
            towerOnSlot = Instantiate(towerToBuild, transform.position + Vector3.up * 0.5f, transform.rotation);
            Debug.Log("Wieża postawiona pomyślnie!");
        }
        else
        {
            Debug.Log("Za mało PI_Tokenów!");
        }
    }
}