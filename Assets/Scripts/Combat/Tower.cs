using UnityEngine;

public class Tower : MonoBehaviour
{
    [Header("Ustawienia Wieży")]
    public float range = 10f;
    public float fireRate = 1f;
    public float damage = 25f;

    [Header("Komponenty")]
    public Transform partToRotate;

    [Header("UI")]
    public GameObject statsPanel; // Przeciągniesz tu panel z hierarchii w Inspektorze

    private float fireCountdown = 0f;

    void Update()
    {
        // Twoja dotychczasowa logika strzelania...
        // (znajdowanie wroga, obrót, strzał)
        fireCountdown -= Time.deltaTime;
    }

    // Unity automatycznie wywołuje tę metodę po kliknięciu w obiekt posiadający Collider
    void OnMouseDown()
    {
        if (statsPanel != null)
        {
            // Sprawdzamy aktualny stan i ustawiamy przeciwny (toggle)
            bool isActive = statsPanel.activeSelf;
            statsPanel.SetActive(!isActive);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}