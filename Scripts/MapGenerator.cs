using UnityEngine;
using System.Collections.Generic;

public class MapGenerator : MonoBehaviour
{
    public GameObject[] prefabs; // Array to store 4 prefabs
    public GameObject attackPointYellowPrefab;
    public GameObject attackPointRedPrefab;
    public GameObject attackPointBlackPrefab;
    public GameObject[] defenderTurretsPrefabs; // Array to store all turret prefabs
    public GameObject basePrefab; // Base prefab
    public GameObject counterGeneratorPrefab; // Counter Generator prefab
    public int mapWidth;
    public int mapHeight;

    private List<Vector3> usedPositions = new List<Vector3>(); // To store used positions

    private void Start()
    {
        mapHeight = PlayerPrefs.GetInt("SliderNum1", 5);
        mapWidth = mapHeight;
        GenerateMap();
    }

    void GenerateMap()
    {
        // Create the map
        for (int x = 0; x < mapWidth; x++)
        {
            for (int z = 0; z < mapHeight; z++)
            {
                // Randomly pick a prefab from the list
                GameObject randomPrefab = prefabs[Random.Range(0, prefabs.Length)];
                Vector3 position = new Vector3(x * 5, 0, z * 5);

                // Instantiate the prefab at the selected position
                Instantiate(randomPrefab, position, Quaternion.identity);
            }
        }

        // Place the attack points (two per color)
        PlaceAttackPoint(attackPointYellowPrefab, 2); 
        PlaceAttackPoint(attackPointRedPrefab, 2); 
        PlaceAttackPoint(attackPointBlackPrefab, 2); 

        // Place the Base and Counter Generator
        PlaceBaseAndCounterGenerator();

        // Place defender turrets randomly on the map
        PlaceDefenderTurrets();
    }

    void PlaceAttackPoint(GameObject attackPointPrefab, int count)
    {
        for (int i = 0; i < count; i++)
        {
            // Find a unique random position for the attack point
            Vector3 randomPosition;

            do
            {
                int randomX = Random.Range(0, mapWidth);
                int randomZ = Random.Range(0, mapHeight);
                randomPosition = new Vector3(randomX * 5, 0, randomZ * 5);
            }
            while (usedPositions.Contains(randomPosition)); 

            // Add the chosen position to the list of used positions
            usedPositions.Add(randomPosition);

            // Instantiate the attack point at the chosen position
            Instantiate(attackPointPrefab, randomPosition, Quaternion.identity);
        }
    }

    void PlaceBaseAndCounterGenerator()
    {
        // Place Base 
        Vector3 basePosition = GetUniquePosition();
        usedPositions.Add(basePosition); 
        Instantiate(basePrefab, basePosition, Quaternion.identity);

        // Place Counter Generator 
        Vector3 counterGeneratorPosition = GetUniquePosition();
        usedPositions.Add(counterGeneratorPosition); 
        Instantiate(counterGeneratorPrefab, counterGeneratorPosition, Quaternion.identity);
    }

    void PlaceDefenderTurrets()
    {
        // Randomly place turrets on the map
        int turretCount = Random.Range(usedPositions.Count, usedPositions.Count * 2); 
        for (int i = 0; i < turretCount; i++)
        {
            Vector3 randomPosition;

            // Find a random position for the turret on the map
            do
            {
                int randomX = Random.Range(0, mapWidth);
                int randomZ = Random.Range(0, mapHeight);
                randomPosition = new Vector3(randomX * 5, 0, randomZ * 5);
            }
            while (usedPositions.Contains(randomPosition)); 
            usedPositions.Add(randomPosition); 

            // Randomly choose one turret prefab from the list
            GameObject selectedTurret = defenderTurretsPrefabs[Random.Range(0, defenderTurretsPrefabs.Length)];
            Instantiate(selectedTurret, randomPosition, Quaternion.identity); 
        }
    }

    // Get a unique position that doesnt overlap with existing positions
    Vector3 GetUniquePosition()
    {
        Vector3 randomPosition;
        do
        {
            int randomX = Random.Range(0, mapWidth);
            int randomZ = Random.Range(0, mapHeight);
            randomPosition = new Vector3(randomX * 5, 0, randomZ * 5);
        }
        while (usedPositions.Contains(randomPosition)); 

        return randomPosition;
    }
}
