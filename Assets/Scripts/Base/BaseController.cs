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
        currentHP = maxHP;
        UpdateUI();
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;
        UpdateUI();
        Debug.Log($"Baza dostała w palnik! Pozostałe HP: {currentHP}");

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
        Debug.Log("KONIEC GRY! Baza zniszczona.");
        Time.timeScale = 0f;
    }
}