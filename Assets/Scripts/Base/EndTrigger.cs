using UnityEngine;

public class EndTrigger : MonoBehaviour
{
    public BaseController baseController;
    public float triggerDistance = 1.5f; // Odległość, przy której wróg "uderza" w bazę

    void Update()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        foreach (GameObject enemy in enemies)
        {
            if (enemy != null)
            {
                float distance = Vector3.Distance(transform.position, enemy.transform.position);
                if (distance <= triggerDistance)
                {
                    if (baseController != null)
                    {
                        baseController.TakeDamage(10);
                    }
                    Destroy(enemy);
                    break; // Niszczymy jednego na klatkę, żeby nie zdjąć całego HP naraz
                }
            }
        }
    }
}