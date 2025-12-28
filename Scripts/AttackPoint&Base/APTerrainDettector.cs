using UnityEngine;

public class APTerrainDettector : MonoBehaviour
{
    public TerrainType currentTerrain;
    public WeatherType currentWeather;
    public DefendType[] currentDefend = { DefendType.None}; 

    private TerrainZone terrainZone;
    private TWeatherDetector TWeatherDetector;
    private DefendZone defendZone; 
    private void OnTriggerStay(Collider other)
    {
        // Detect terrain
        terrainZone = other.GetComponent<TerrainZone>();
        if (terrainZone != null)
        {
            currentTerrain = terrainZone.terrainType;
        }

        // Detect weather
        TWeatherDetector = other.GetComponent<TWeatherDetector>();
        if (TWeatherDetector != null)
        {
            currentWeather = TWeatherDetector.currentWeather;
        }

        // Detect DefendZone and add the DefendType to the list
        defendZone = other.GetComponent<DefendZone>();
        if (defendZone != null)
        {
            // Add the defendType to the currentDefend array if not already added
            bool isTypeAlreadyAdded = false;
            foreach (DefendType type in currentDefend)
            {
                if (type == defendZone.defendType)
                {
                    isTypeAlreadyAdded = true;
                    break;
                }
            }

            if (!isTypeAlreadyAdded)
            {
                // Expand the currentDefend array and add the new defendType
                System.Array.Resize(ref currentDefend, currentDefend.Length + 1);
                currentDefend[currentDefend.Length - 1] = defendZone.defendType;
            }
        }
    }
}