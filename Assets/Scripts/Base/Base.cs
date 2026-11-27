using UnityEngine;

public class Base : MonoBehaviour
{
    public static bool isGameOver = false;

    void Start()
    {
        isGameOver = false;
        Time.timeScale = 1f; // Upewniamy się, że gra leci normalnie na starcie
    }

    void OnTriggerEnter(Collider other)
    {
        // Sprawdzamy, czy obiekt, który wjechał w bazę, ma tag "Enemy"
        if (other.CompareTag("Enemy"))
        {
            GameOver();
        }
    }

    void GameOver()
    {
        if (isGameOver) return;//zabezpieczenie przed wielokrotnym wywołaniem
        isGameOver = true;

        Debug.Log("KONIEC GRY! Wróg dotarł do bazy.");

        // Zatrzymujemy czas w grze natychmiast
        Time.timeScale = 0f;

        // Tutaj w przyszłości podepniesz wyskoczenie panelu Game Over UI
    }
}