using UnityEngine;

// READY: makes enemies one after the other
public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs;
    public Transform[] spawnPoints;
    public int howMany = 15;
    public float timeBetweenEnemies = 2f;

    int spawned;
    float nextSpawnTime;

    void Update()
    {
        if (!GameManager.Instance.IsPlaying) return;
        if (spawned >= howMany) return;
        if (Time.time < nextSpawnTime) return;

        nextSpawnTime = Time.time + timeBetweenEnemies;
        Transform point = spawnPoints[spawned % spawnPoints.Length];
        GameObject enemy = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        Instantiate(enemy, point.position, point.rotation);
        spawned++;
    }
}
