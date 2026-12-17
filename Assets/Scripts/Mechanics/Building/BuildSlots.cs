using UnityEngine;

public class BuildSlot : MonoBehaviour
{
    private GameObject towerOnSlot;
    public int towerCost = 100;

    void OnMouseDown()
    {
        if (towerOnSlot != null)
            return;


        GameObject towerToBuild = BuildManager.Instance.GetTowerToBuild();
        if (towerToBuild == null)
            return;

        if (LevelGameManager.Instance != null && LevelGameManager.Instance.SpendMoney(towerCost))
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