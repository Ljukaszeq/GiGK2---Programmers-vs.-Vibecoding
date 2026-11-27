using UnityEngine;

public class EnemyHP : MonoBehaviour
{
    [Header("Statystyki Wroga")]
    public float maxHealth = 100f;
    private float currentHealth;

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
        // TO DO: wypadanie PI-Tokenów (ekonomia z GDD)
        Destroy(gameObject);
    }
}