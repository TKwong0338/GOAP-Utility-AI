using UnityEngine;

public class TWeatherDetector : MonoBehaviour
{
    public WeatherType currentWeather;

    private string snowTag = "TerritorySnow";
    private string stormTag = "TerritoryStorm";
    private string fogTag = "TerritoryFog";

    void Start()
    {
        // Check the tag of the GameObject this script is attached to
        switch (gameObject.tag)
        {
            case "TerritorySnow":
                currentWeather = WeatherType.Snow; 
                break;
            case "TerritoryStorm":
                currentWeather = WeatherType.Storm; 
                break;
            case "TerritoryFog":
                currentWeather = WeatherType.Fog; 
                break;
            default:
                currentWeather = WeatherType.Sunny; 
                break;
        }
    }
}
