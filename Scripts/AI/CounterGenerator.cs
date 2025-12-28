using UnityEngine;

public class CounterGenerator : MonoBehaviour
{
    public GameObject[] counterPrefabs;
    public float spawnInterval = 120f;

    void Start()
    {
        InvokeRepeating(nameof(GenerateCounter), 0f, spawnInterval);
    }

    private void GenerateCounter()
    {
        int randomIndex = Random.Range(0, counterPrefabs.Length);
        GameObject selectedPrefab = counterPrefabs[randomIndex];

        Instantiate(selectedPrefab, transform.position, transform.rotation);
    }
}
