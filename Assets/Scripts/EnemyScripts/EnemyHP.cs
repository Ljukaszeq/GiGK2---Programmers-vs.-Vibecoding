using UnityEngine;

public class EnemyHP : MonoBehaviour
{
    public float maxHealth = 100f;
    private float currentHealth;

    [Header("Nagroda")]
    public int rewardValue = 25; // Ile PI_Tokenów dostania gracz za tego wroga

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddMoney(rewardValue);
        }
        Destroy(gameObject);
    }
}