using TMPro;
using UnityEngine;

public class GitCoinsDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text coinsText;
    [SerializeField] private string textFormat = "<color=#FF5A00><b>GC:</b></color> {0}";

    private void OnEnable()
    {
        var manager = GameProgressManager.Instance;
        manager.OnGitCoinsChanged += UpdateDisplay;
        UpdateDisplay(manager.GitCoins);
    }

    private void OnDisable()
    {
        if (GameProgressManager.HasInstance)
            GameProgressManager.Instance.OnGitCoinsChanged -= UpdateDisplay;
    }

    private void UpdateDisplay(int amount)
    {
        if (coinsText != null)
            coinsText.text = string.Format(textFormat, amount);
    }
}