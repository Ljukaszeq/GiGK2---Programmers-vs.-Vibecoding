using UnityEngine;
using TMPro;

public class Tower : MonoBehaviour
{
    public float range = 10f;
    public float fireRate = 1f;
    private float fireCountdown = 0f;
    public float damage = 25f;

    [Header("Obrót")]
    public Transform partToRotate;
    public float turnSpeed = 10f;

    [Header("Strzelanie")]
    public GameObject bulletPrefab;
    public Transform[] firePoints;
    private int currentFirePointIndex = 0;

    [Header("UI")]
    public GameObject statsPanel;
    public TextMeshProUGUI statsText;

    private Transform target;

    void Start()
    {
        if (GameProgressManager.HasInstance)
        {
            fireRate *= GameProgressManager.Instance.AttackSpeedMultiplier;
        }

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

        LockOnTarget();

        if (fireCountdown <= 0f)
        {
            Shoot();
            fireCountdown = 1f / fireRate;
        }

        fireCountdown -= Time.deltaTime;
    }

    void LockOnTarget()
    {
        if (partToRotate == null)
            return;

        Vector3 dir = target.position - partToRotate.position;
        dir.y = 0f;

        if (dir == Vector3.zero)
            return;

        Quaternion lookRotation = Quaternion.LookRotation(dir);
        partToRotate.rotation = Quaternion.Lerp(partToRotate.rotation, lookRotation, Time.deltaTime * turnSpeed);
    }

  void Shoot()
    {
        if (bulletPrefab == null || firePoints == null || firePoints.Length == 0)
            return;

        Transform currentPoint = firePoints[currentFirePointIndex];

        GameObject bulletGO = Instantiate(bulletPrefab, currentPoint.position, currentPoint.rotation);
        Bullet bullet = bulletGO.GetComponent<Bullet>();

        if (bullet != null)
        {
            bullet.Seek(target, damage);
        }

        currentFirePointIndex = (currentFirePointIndex + 1) % firePoints.Length;
    }

    void OnMouseDown()
    {
        if (statsPanel != null)
        {
            bool isActive = statsPanel.activeSelf;
            statsPanel.SetActive(!isActive);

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