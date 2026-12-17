using UnityEngine;
using System.Collections;

public class WaveSpawner : MonoBehaviour
{
    [Header("Ustawienia Fali")]
    public GameObject[] enemyPrefabs; 
    public Transform spawnPoint;
    public Transform[] waypoints;

    public float timeBetweenWaves = 5f;
    public int maxWaves = 15; 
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
        if (wavesCompleted)
        {
            if (GameObject.FindGameObjectsWithTag("Enemy").Length == 0)
            {
                LevelGameManager.Instance.WinGame();
                enabled = this.enabled = false;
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
        enemyGO.tag = "Enemy";

        EnemyPathing pathing = enemyGO.GetComponent<EnemyPathing>();
        if (pathing != null)
        {
            pathing.waypoints = waypoints;
        }
    }
}