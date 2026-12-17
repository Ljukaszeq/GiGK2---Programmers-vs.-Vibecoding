using UnityEngine;

public class ShopButton : MonoBehaviour
{
    public GameObject towerPrefab;

    public void SelectTower()
    {
        if (BuildManager.Instance != null)
        {
            BuildManager.Instance.SetTowerToBuild(towerPrefab);
            Debug.Log("Wybrano wieżę do budowy!");
        }
    }
}