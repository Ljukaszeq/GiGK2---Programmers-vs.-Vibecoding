using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class LevelGameManager : MonoBehaviour
{
    public static LevelGameManager Instance;

    [Header("Nagroda za poziom")]
    public int levelNumber = 1;
    public int baseGitCoinReward = 500;

    [Header("Ekonomia")]
    public int money = 150;
    public TextMeshProUGUI moneyText;

    [Header("Panels UI")]
    public GameObject winPanel;
    public GameObject gameOverPanel;

    private bool gameEnded = false;
    public GameObject pausePanel;
    private bool isPaused = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        if (GameProgressManager.HasInstance)
        {
            money += GameProgressManager.Instance.BonusStartPiTokens;
        }

        UpdateUI();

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
    void Update()
    {
        if (gameEnded) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        if (pausePanel != null) pausePanel.SetActive(isPaused);
        Time.timeScale = isPaused ? 0f : 1f;
    }

    public void ResumeGame()
    {
        if (!isPaused) return;
        TogglePause();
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
        if (GameProgressManager.HasInstance)
        {
            GameProgressManager.Instance.CompleteLevel(levelNumber, baseGitCoinReward);
        }
        Debug.Log("Wygrana - włączam panel!");
        if (winPanel != null) winPanel.SetActive(true);
        Time.timeScale = 0f; 
    }

    public void LoseGame()
    {
        if (gameEnded) return;
        gameEnded = true;
        Debug.Log("Przegrana - włączam panel!");
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0f; 
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void ReturnToHub()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Hub");
    }
}