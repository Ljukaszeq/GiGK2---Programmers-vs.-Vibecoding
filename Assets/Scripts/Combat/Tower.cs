using UnityEngine;
using TMPro;

public class Tower : MonoBehaviour
{
    public float range = 10f;
    public float fireRate = 1f;
    private float fireCountdown = 0f;
    public float damage = 25f;

    [Header("UI")]
    public GameObject statsPanel;
    public TextMeshProUGUI statsText; // Przeciągniesz tutaj komponent Text (TMP) z panelu

    private Transform target;

    void Start()
    {
        InvokeRepeating("UpdateTarget", 0f, 0.5f);
    }

    void UpdateTarget()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        float shortestDistance = Mathf.Infinity;
        GameObject nearestEnemy = null;

        foreach (GameObject enemy in enemies)
        {
            float distanceToEnemy = Vector3.Distance(transform.position, enemy.transform.position);
            if (distanceToEnemy < shortestDistance)
            {
                shortestDistance = distanceToEnemy;
                nearestEnemy = enemy;
            }
        }

        if (nearestEnemy != null && shortestDistance <= range)
        {
            target = nearestEnemy.transform;
        }
        else
        {
            target = null;
        }
    }

    void Update()
    {
        if (target == null)
            return;

        if (fireCountdown <= 0f)
        {
            Shoot();
            fireCountdown = 1f / fireRate;
        }

        fireCountdown -= Time.deltaTime;
    }

    void Shoot()
    {
        EnemyHP enemyHP = target.GetComponent<EnemyHP>();
        if (enemyHP != null)
        {
            enemyHP.TakeDamage(damage);
        }
    }

    void OnMouseDown()
    {
        if (statsPanel != null)
        {
            bool isActive = statsPanel.activeSelf;
            statsPanel.SetActive(!isActive);

            // Jeśli panel się włącza, aktualizujemy tekst statystyk
            if (!isActive && statsText != null)
            {
                statsText.text = $"Zasięg: {range}\nObrażenia: {damage}\nSzybkość Strzału: {fireRate}";
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}