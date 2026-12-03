using UnityEngine;
using System.Collections;

public class WaveSpawner : MonoBehaviour
{
    [Header("Ustawienia Fali")]
    public GameObject[] enemyPrefabs; // Tablica różnych wrogów (Kula i USB)
    public Transform spawnPoint;
    public Transform[] waypoints;

    public float timeBetweenWaves = 5f;
    private float countdown;
    private int waveIndex = 0;
    private bool isSpawning = false;

    void Start()
    {
        countdown = timeBetweenWaves;
    }

    void Update()
    {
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
    }

    void SpawnEnemy()
    {
        if (enemyPrefabs.Length == 0) return;

        // Losujemy jednego z dostępnych wrogów (np. kulę lub USB)
        int randomIndex = Random.Range(0, enemyPrefabs.Length);
        GameObject selectedEnemyPrefab = enemyPrefabs[randomIndex];

        GameObject enemyGO = Instantiate(selectedEnemyPrefab, spawnPoint.position, selectedEnemyPrefab.transform.rotation);
        EnemyPathing pathing = enemyGO.GetComponent<EnemyPathing>();
        if (pathing != null)
        {
            pathing.waypoints = waypoints;
        }
    }
}