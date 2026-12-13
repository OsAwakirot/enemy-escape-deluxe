using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform player;

    public float firstSpawnTime = 1f;
    public float spawnInterval = 5f;

    void Start()
    {
        InvokeRepeating("SpawnEnemy", firstSpawnTime, spawnInterval);
    }

    void SpawnEnemy()
    {
        Vector3 pos = new Vector3(
            Random.Range(-8f, 8f),
            1f,
            Random.Range(-8f, 8f)
        );

        GameObject enemy = Instantiate(enemyPrefab, pos, Quaternion.identity);

        enemy.GetComponent<EnemyAI>().player = player;
    }
}