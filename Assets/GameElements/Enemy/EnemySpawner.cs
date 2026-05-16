using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;

    public float baseSpawnIntervalMin = 2.5f;
    public float baseSpawnIntervalMax = 4f;
    public float spawnIntervalDecreasePerLevel = 0.2f;
    public float minimumSpawnInterval = 0.8f;
    public float spawnX = 12f;
    public float spawnYMin = -4f;
    public float spawnYMax = 4f;

    // Reference to player level
    private PlayerStats playerStats;

    void Start()
    {
        playerStats = FindObjectOfType<PlayerStats>();
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            float level = playerStats != null ? playerStats.currentLevel : 1;

            float minInterval =
                baseSpawnIntervalMin - (level - 1) * spawnIntervalDecreasePerLevel;
            float maxInterval =
                baseSpawnIntervalMax - (level - 1) * spawnIntervalDecreasePerLevel;

            minInterval = Mathf.Max(minInterval, minimumSpawnInterval);
            maxInterval = Mathf.Max(maxInterval, minimumSpawnInterval);

            float waitTime = Random.Range(minInterval, maxInterval);
            yield return new WaitForSeconds(waitTime);

            SpawnEnemy();
        }
    }

    void SpawnEnemy()
    {
        float randomY = Random.Range(spawnYMin, spawnYMax);
        Vector3 spawnPos = new Vector3(spawnX, randomY, 0f);

        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }

}
