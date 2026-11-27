using UnityEngine;

public class Tower : MonoBehaviour
{
    [Header("Ustawienia Wieży")]
    public float range = 10f;          // Zasięg wieży
    public float fireRate = 1f;        // Ile razy na sekundę strzela
    public float damage = 25f;         // Obrażenia zadawane przy jednym strzale

    [Header("Komponenty")]
    public Transform partToRotate;     // Obiekt/lufa do obracania

    private float fireCountdown = 0f;

    void Update()
    {
        // 1. Szukanie najbliższego wroga
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        Transform closestEnemy = null;
        float shortestDistance = Mathf.Infinity;

        foreach (GameObject enemy in enemies)
        {
            float distanceToEnemy = Vector3.Distance(transform.position, enemy.transform.position);
            if (distanceToEnemy < shortestDistance)
            {
                shortestDistance = distanceToEnemy;
                closestEnemy = enemy.transform;
            }
        }

        // 2. Jeśli wróg jest w zasięgu, obracaj się i strzelaj
        if (closestEnemy != null && shortestDistance <= range)
        {
            RotateTowards(closestEnemy);

            // Licznik czasu do strzału
            if (fireCountdown <= 0f)
            {
                Shoot(closestEnemy);
                fireCountdown = 1f / fireRate;
            }
        }

        fireCountdown -= Time.deltaTime;
    }

    void RotateTowards(Transform target)
    {
        Vector3 direction = target.position - transform.position;
        direction.y = 0; // Blokujemy pochylanie w górę/dół

        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            Transform targetToRotate = partToRotate != null ? partToRotate : transform;
            targetToRotate.rotation = Quaternion.Slerp(targetToRotate.rotation, lookRotation, Time.deltaTime * 10f);
        }
    }

    void Shoot(Transform target)
    {
        // Rysujemy czerwoną linię w oknie Scene jako wizualny strzał lasera
        Debug.DrawLine(transform.position, target.position, Color.red, 0.2f);

        // Pobieramy komponent EnemyHP z wroga i zadajemy mu obrażenia zamiast natychmiastowego niszczenia
        EnemyHP enemyHP = target.GetComponent<EnemyHP>();
        if (enemyHP != null)
        {
            enemyHP.TakeDamage(damage);
            Debug.Log("Wieża uderzyła wroga laserem!");
        }
    }

    // Rysowanie zasięgu wieży na scenie
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}