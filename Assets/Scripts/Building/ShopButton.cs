using UnityEngine;

public class ShopButton : MonoBehaviour
{
    public GameObject towerPrefab; // Tutaj przeciągniesz prefab wieży

    // Ta funkcja zostanie wywołana po kliknięciu przycisku w grze
    public void SelectTower()
    {
        if (BuildManager.Instance != null)
        {
            BuildManager.Instance.SetTowerToBuild(towerPrefab);
            Debug.Log("Wybrano wieżę do budowy!");
        }
    }
}