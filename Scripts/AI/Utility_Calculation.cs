using System.Collections.Generic;
using UnityEngine;

public class Calculation : MonoBehaviour
{
    public UnitType BestUnit { get; private set; }
    public DefenderType BestDefendUnit { get; private set; }
    public Transform CurrentAttackPoint { get; set; }
    public DebugTool DebugTool;


    public struct UnitScore
    {
        public UnitType Unit;
        public float Score;

        public UnitScore(UnitType unit, float score)
        {
            Unit = unit;
            Score = score;
        }
    }
    public struct DefenderScore
    {
        public DefenderType Defender;
        public float Score;

        public DefenderScore(DefenderType defender, float score)
        {
            Defender = defender;
            Score = score;
        }
    }


    // === 1. Define per-unit weights ===
    private readonly Dictionary<UnitType, float> unitWeights = new()
    {
        { UnitType.Troops, 0.4f },
        { UnitType.ArmorTeam, 0.5f },
        { UnitType.AirForce, 0.6f },
        { UnitType.Missile, 0.01f }
    };
    // === 2. Define terrain utilities for each unit ===
    private readonly Dictionary<UnitType, Dictionary<TerrainType, float>> terrainUtility = new()
    {
        {
            UnitType.Troops, new Dictionary<TerrainType, float>
            {
                { TerrainType.Jungle, 0.8f },
                { TerrainType.Desert, 0.4f },
                { TerrainType.City, 0.6f }
            }
        },
        {
            UnitType.ArmorTeam, new Dictionary<TerrainType, float>
            {
                { TerrainType.Jungle, 0.5f },
                { TerrainType.Desert, 0.9f },
                { TerrainType.City, 0.6f }
            }
        },
        {
            UnitType.AirForce, new Dictionary<TerrainType, float>
            {
                { TerrainType.Jungle, 0.4f },
                { TerrainType.Desert, 0.7f },
                { TerrainType.City, 0.9f }
            }
        },
        {
            UnitType.Missile, new Dictionary<TerrainType, float>
            {
                { TerrainType.Jungle, 0.9f },
                { TerrainType.Desert, 0.9f },
                { TerrainType.City, 0.9f }
            }
        }
    };
    // === 3. Define weather utilities for each unit ===
    private readonly Dictionary<UnitType, Dictionary<WeatherType, float>> weatherUtility = new()
    {
        {
            UnitType.Troops, new Dictionary<WeatherType, float>
            {
                { WeatherType.Sunny, 0.9f },
                { WeatherType.Storm, 0.6f },
                { WeatherType.Snow, 0.8f },
                { WeatherType.Fog, 0.4f }
            }
        },
        {
            UnitType.ArmorTeam, new Dictionary<WeatherType, float>
            {
                { WeatherType.Sunny, 0.9f },
                { WeatherType.Storm, 0.7f },
                { WeatherType.Snow, 0.4f },
                { WeatherType.Fog, 0.4f }
            }
        },
        {
            UnitType.AirForce, new Dictionary<WeatherType, float>
            {
                { WeatherType.Sunny, 0.9f },
                { WeatherType.Storm, 0.2f },
                { WeatherType.Snow, 0.2f },
                { WeatherType.Fog, 0.4f }
            }
        },
        {
            UnitType.Missile, new Dictionary<WeatherType, float>
            {
                { WeatherType.Sunny, 0.9f },
                { WeatherType.Storm, 0.9f },
                { WeatherType.Snow, 0.9f },
                { WeatherType.Fog, 0.9f }
            }
        }
    };

    private readonly Dictionary<UnitType, Dictionary<DefendType, float>> defendUtility = new()
    {
        {
            UnitType.Troops, new Dictionary<DefendType, float>
            {
                { DefendType.None, 0.9f},
                { DefendType.troopDF, 0.1f },
                { DefendType.armorDF, 0.5f },
                { DefendType.airDF, 0.9f }
            }
        },
        {
            UnitType.ArmorTeam, new Dictionary<DefendType, float>
            {
                { DefendType.None, 0.9f},
                { DefendType.troopDF, 0.5f },
                { DefendType.armorDF, 0.1f },
                { DefendType.airDF, 0.9f }
            }
        },
        {
            UnitType.AirForce, new Dictionary<DefendType, float>
            {
                { DefendType.None, 0.9f},
                { DefendType.troopDF, 0.9f },
                { DefendType.armorDF, 0.5f },
                { DefendType.airDF, 0.1f }
            }
        },
        {
            UnitType.Missile, new Dictionary<DefendType, float>
            {
                { DefendType.None, 0.9f},
                { DefendType.troopDF, 0.9f },
                { DefendType.armorDF, 0.9f },
                { DefendType.airDF, 0.9f }
            }
        }
    };

    // === 4. Core calculation ===
    public float GetUtility(UnitType unit, TerrainType t, WeatherType w, DefendType[] defendTypes)
    {
        float terrainScore = terrainUtility[unit][t];
        float weatherScore = weatherUtility[unit][w];
        float defendScore = 1f;

        foreach (var defend in defendTypes)
        {
            defendScore *= defendUtility[unit][defend];
        }

        float weight = unitWeights[unit];

        return weight * terrainScore * weatherScore * defendScore;
    }
    // === 5. Store the unit ===
    public List<UnitScore> GetRankedUnits(TerrainType t, WeatherType w, DefendType[] defendTypes)
    {
        List<UnitScore> scores = new List<UnitScore>();

        // Calculate utilities for all units
        foreach (UnitType unit in unitWeights.Keys)
        {
            float score = GetUtility(unit, t, w, defendTypes);
            scores.Add(new UnitScore(unit, score));
        }

        // Sort descending (highest score = best)
        scores.Sort((a, b) => b.Score.CompareTo(a.Score));

        // Debug print ranking
        foreach (var s in scores)
        {
           if(s.Unit == UnitType.Troops)
            {
                DebugTool.setTroop(s.Score);
            }
            else if (s.Unit == UnitType.ArmorTeam)
            {
                DebugTool.setArmor(s.Score);
            }
            else if (s.Unit == UnitType.AirForce)
            {
                DebugTool.setAir(s.Score);
            }
            else if (s.Unit == UnitType.Missile)
            {
                DebugTool.setMissile(s.Score);
            }

        }

        return scores;
    }
    public UnitType SelectBestUnit(TerrainType t, WeatherType w, DefendType[] defendTypes)
    {
        BestUnit = GetRankedUnits(t, w, defendTypes)[0].Unit;
        return BestUnit;
    }

    // =========== Defender ============= //
    private readonly Dictionary<DefenderType, float> defenderWeights = new()
    {
        {DefenderType.D1, 0.9f },
        {DefenderType.D2, 0.9f },
        {DefenderType.D3, 0.9f }
    };

    private readonly Dictionary<DefenderType, Dictionary<AIunitType, float>> AIUnitUtility = new()
    {
        {
            DefenderType.D1, new Dictionary<AIunitType, float>
            {
                { AIunitType.C1, 0.5f },
                { AIunitType.C2, 0.1f },
                { AIunitType.C3, 0.9f }
            }
        },

        {
            DefenderType.D2, new Dictionary<AIunitType, float>
            {
                { AIunitType.C1, 0.9f },
                { AIunitType.C2, 0.5f },
                { AIunitType.C3, 0.1f }
            }
        },

        {
            DefenderType.D3, new Dictionary<AIunitType, float>
            {
                { AIunitType.C1, 0.1f },
                { AIunitType.C2, 0.9f },
                { AIunitType.C3, 0.5f }
            }
        },
    };

    public float GetDefenderUtility(DefenderType unit, AIunitType u)
    {
        float aiUnitScore = AIUnitUtility[unit][u];

        float weight = defenderWeights[unit];

        return weight * aiUnitScore;
    }
    public List<DefenderScore> GetRankedDefenders(AIunitType u)
    {
        List<DefenderScore> scores = new List<DefenderScore>();

        foreach (DefenderType defender in defenderWeights.Keys)
        {
            float score = GetDefenderUtility(defender, u);
            scores.Add(new DefenderScore(defender, score));
        }

        // Sort descending (best first)
        scores.Sort((a, b) => b.Score.CompareTo(a.Score));

        return scores;
    }
    public DefenderType SelectBestDefender(AIunitType u)
    {
        BestDefendUnit = GetRankedDefenders(u)[0].Defender;
        return BestDefendUnit;
    }

}
