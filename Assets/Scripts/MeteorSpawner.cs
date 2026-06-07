using UnityEngine;

public class MeteorSpawner : MonoBehaviour
{
    public GameObject meteorPrefab;

    public float startDelay = 5f;
    public float spawnRate = 4f;

    public float minX = -4f;
    public float maxX = 4f;

    // All meteors spawn from the midline
    public float spawnY = 0.5f;

    private float nextSpawnTime;

    void Start()
    {
        nextSpawnTime = Time.time + startDelay;
    }

    void Update()
    {
        if (Time.time >= nextSpawnTime)
        {
            SpawnMeteor();
            nextSpawnTime = Time.time + spawnRate;
        }
    }

    void SpawnMeteor()
    {
        float randomX = Random.Range(minX, maxX);

        Vector3 spawnPosition = new Vector3(randomX, spawnY, 0f);

        Instantiate(meteorPrefab, spawnPosition, Quaternion.identity);
    }
}