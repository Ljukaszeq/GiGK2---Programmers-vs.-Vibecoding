using UnityEngine;

public class BuildManager : MonoBehaviour
{
    public static BuildManager Instance;

    private GameObject towerToBuild;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void SetTowerToBuild(GameObject towerPrefab)
    {
        towerToBuild = towerPrefab;
    }

    public GameObject GetTowerToBuild()
    {
        return towerToBuild;
    }
}