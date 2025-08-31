using UnityEngine;

public class PillarSpawner : MonoBehaviour
{
    public GameObject pillarPrefab;
    public float spawnRate = 2f;
    public float minY = -3f;
    public float maxY = 3f;

    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnRate)
        {
            SpawnPillar();
            timer = 0f;
        }
    }

    void SpawnPillar()
    {
        float randomY = Random.Range(minY, maxY);
        Vector3 spawnPosition = new Vector3(transform.position.x, transform.position.y + randomY, 0f);
        Instantiate(pillarPrefab, spawnPosition, Quaternion.identity);
    }
}
