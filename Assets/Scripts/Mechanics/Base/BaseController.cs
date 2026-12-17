using UnityEngine;
using TMPro;

public class BaseController : MonoBehaviour
{
    public int maxHP = 100;
    private int currentHP;

    [Header("UI")]
    public TextMeshProUGUI baseHPText;

    void Start()
    {
        if (GameProgressManager.HasInstance)
        {
            maxHP = Mathf.RoundToInt(maxHP * GameProgressManager.Instance.BaseHpMultiplier);
        }

        currentHP = maxHP;
        UpdateUI();
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;
        UpdateUI();
        Debug.Log($"Wróg zaatakował bazę! Pozostałe HP: {currentHP}");

        if (currentHP <= 0)
        {
            GameOver();
        }
    }

    void UpdateUI()
    {
        if (baseHPText != null)
        {
            baseHPText.text = $"HP Bazy: {currentHP}/{maxHP}";
        }
    }

    void GameOver()
    {
        LevelGameManager.Instance.LoseGame();
        Time.timeScale = 0f;
    }
}