using UnityEngine;
using UnityEngine.UI;

public class EnemyHP : MonoBehaviour
{
    public float maxHealth = 100f;
    private float currentHealth;

    [Header("Nagroda")]
    public int rewardValue = 25;

    [Header("UI")]
    public Image healthBarFill;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        UpdateHealthBar();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateHealthBar()
    {
        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = Mathf.Clamp01(currentHealth / maxHealth);
        }
    }

    void Die()
    {
        if (LevelGameManager.Instance != null)
        {
            LevelGameManager.Instance.AddMoney(rewardValue);
        }
        Destroy(gameObject);
    }
}