using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject smallPrefab;
    public GameObject mediumPrefab;
    public int smallCount = 5;
    public int mediumCount = 3;

    // Area to spawn inside (relative to this object)
    public float minX = -3.5f;
    public float maxX = 3.5f;
    public float minY = -4.5f;
    public float maxY = 4.5f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnGroup(smallPrefab, smallCount);
        SpawnGroup(mediumPrefab, mediumCount);
    }

    void SpawnGroup(GameObject prefab, int count)
    {
        if (prefab == null || count <= 0) return;

        for (int i = 0; i < count; i++)
        {
            Vector2 pos = new Vector2(
                Random.Range(minX, maxX),
                Random.Range(minY, maxY)
            );

            Instantiate(prefab, pos, Quaternion.identity);

        
        }
    }
}
