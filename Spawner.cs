using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject[] obstacles;
    public GameObject bonePrefab;
    public Transform[] spawnPoints;
    public float spawnInterval = 2f;

    void Start()
    {
        InvokeRepeating("SpawnObjects", 1f, spawnInterval);
    }

    void SpawnObjects()
    {
        int lane = Random.Range(0, spawnPoints.Length);

        // Random choice: obstacle or bone
        if (Random.value > 0.5f)
        {
            Instantiate(obstacles[Random.Range(0, obstacles.Length)], spawnPoints[lane].position, Quaternion.identity);
        }
        else
        {
            Instantiate(bonePrefab, spawnPoints[lane].position, Quaternion.identity);
        }
    }
}