using UnityEngine;
using System.Collections;

public class WaveSpawner : MonoBehaviour
{
    [Header("Ustawienia Fali")]
    public GameObject[] enemyPrefabs; // Tablica różnych wrogów (Kula i USB)
    public Transform spawnPoint;
    public Transform[] waypoints;

    public float timeBetweenWaves = 5f;
    public int maxWaves = 10; // Maksymalna liczba fal do wygranej
    private float countdown;
    private int waveIndex = 0;
    private bool isSpawning = false;
    private bool wavesCompleted = false;

    void Start()
    {
        countdown = timeBetweenWaves;
    }

    void Update()
    {
        // Jeśli skończyliśmy wszystkie fale, sprawdzamy czy wrogowie zniknęli z planszy
        if (wavesCompleted)
        {
            // Szukamy obiektów z tagiem "Enemy"
            if (GameObject.FindGameObjectsWithTag("Enemy").Length == 0)
            {
                GameManager.Instance.WinGame();
                enabled = this.enabled = false; // Wyłączamy skrypt, żeby się nie pętlił
            }
            return;
        }

        if (isSpawning) return;

        if (countdown <= 0f)
        {
            StartCoroutine(SpawnWave());
            countdown = timeBetweenWaves;
            return;
        }

        countdown -= Time.deltaTime;
    }

    IEnumerator SpawnWave()
    {
        isSpawning = true;
        waveIndex++;
        Debug.Log($"Rozpoczyna się fala nr: {waveIndex}");

        int enemiesInWave = waveIndex * 3;

        for (int i = 0; i < enemiesInWave; i++)
        {
            SpawnEnemy();
            yield return new WaitForSeconds(0.5f);
        }

        isSpawning = false;

        // Jeśli to była ostatnia fala, zmieniamy flagę
        if (waveIndex >= maxWaves)
        {
            wavesCompleted = true;
        }
    }

    void SpawnEnemy()
    {
        if (enemyPrefabs.Length == 0) return;

        int randomIndex = Random.Range(0, enemyPrefabs.Length);
        GameObject selectedEnemyPrefab = enemyPrefabs[randomIndex];

        GameObject enemyGO = Instantiate(selectedEnemyPrefab, spawnPoint.position, selectedEnemyPrefab.transform.rotation);

        // Upewnij się, że Twoje prefabry wrogów mają ustawiony Tag "Enemy" w Unity!
        enemyGO.tag = "Enemy";

        EnemyPathing pathing = enemyGO.GetComponent<EnemyPathing>();
        if (pathing != null)
        {
            pathing.waypoints = waypoints;
        }
    }
}