using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    public GameObject targetPrefab;

    void Start()
    {
        InvokeRepeating("SpawnTarget", 1f, 1.5f);
    }

    void SpawnTarget()
    {
        float x = Random.Range(-7f, 7f);
        Instantiate(targetPrefab, new Vector2(x, 4f), Quaternion.identity);
    }
}