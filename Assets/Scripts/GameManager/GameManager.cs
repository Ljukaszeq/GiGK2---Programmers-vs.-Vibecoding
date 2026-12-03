using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Ekonomia")]
    public int money = 150;
    public TextMeshProUGUI moneyText;

    [Header("Panels UI")]
    public GameObject winPanel;
    public GameObject gameOverPanel;

    private bool gameEnded = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        UpdateUI();

        // Na start upewniamy się, że panele są wyłączone, a czas płynie normalnie
        if (winPanel != null) winPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void AddMoney(int amount)
    {
        money += amount;
        UpdateUI();
    }

    public bool SpendMoney(int amount)
    {
        if (money >= amount)
        {
            money -= amount;
            UpdateUI();
            return true;
        }
        return false;
    }

    void UpdateUI()
    {
        if (moneyText != null)
        {
            moneyText.text = $"PI_Tokeny: {money}";
        }
    }

    // --- Warunki Koniec Gry ---

    public void WinGame()
    {
        if (gameEnded) return;
        gameEnded = true;
        Debug.Log("Wygrana - włączam panel!");
        if (winPanel != null) winPanel.SetActive(true);
        Time.timeScale = 0f; // Zatrzymuje grę
    }

    public void LoseGame()
    {
        if (gameEnded) return;
        gameEnded = true;
        Debug.Log("Przegrana - włączam panel!");
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0f; // Zatrzymuje grę
    }

    // Podepnij tę funkcję pod przycisk "Restart" w UI
    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}