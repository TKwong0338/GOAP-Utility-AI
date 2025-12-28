using Unity.VisualScripting;
using UnityEngine;

public class GenerateUnit : MonoBehaviour
{
    private ResourceManager ResourceManager;

    public UnitType selectedUnit;

    public void Start()
    {
        ResourceManager = GetComponent<ResourceManager>();
    }
    public void setUnit(int i)
    {
        switch (i)
        {
            case 0:
                selectedUnit = UnitType.Troops;
                ResourceManager.setMinuzNum(50);
                break;
            case 1:
                selectedUnit = UnitType.ArmorTeam;
                ResourceManager.setMinuzNum(200);
                break;
            case 2:
                selectedUnit = UnitType.AirForce;
                ResourceManager.setMinuzNum(450);
                break;
            case 3:
                selectedUnit = UnitType.Missile;
                ResourceManager.setMinuzNum(900);
                break;
        }
       
    }
    public UnitType GetUnit()
    {
        return selectedUnit;
    }
}
