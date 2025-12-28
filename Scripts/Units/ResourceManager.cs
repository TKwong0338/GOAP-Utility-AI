using UnityEngine;
using TMPro;
using static UnityEngine.UI.Image;

public class ResourceManager : MonoBehaviour
{

    public GameObject SelectedTarget;
    public Vector3 deployPlace;
    public TextMeshProUGUI resourceText;
    public int resourceNum;
    public int minuzNum;

    public Texture2D selectCursor;
    public Vector2 hotSpot = Vector2.zero;

    private GenerateUnit GenerateUnit;
    private UnitType selectedUnit;
    private Camera cam;
    private bool isDeploying = false;
    private LayerMask territoryLayer;
    private LayerMask unitLayer;
    private LayerMask apLayer;

    public GameObject troopsPrefab;
    public GameObject armorPrefab;
    public GameObject airPrefab;
    public GameObject missilePrefab;

    void Start()
    {
        GenerateUnit = GetComponent<GenerateUnit>();
        cam = Camera.main;
        InvokeRepeating("IncrementResource", 1f, 1f);
        territoryLayer = LayerMask.GetMask("Terrain");
        unitLayer = LayerMask.GetMask("Unit");
        apLayer = LayerMask.GetMask("Attack Point");

    }
    void IncrementResource()
    {
        if(resourceNum < 9999)
        {
            resourceNum += 5;
        }
        resourceText.text = resourceNum.ToString();
    }
    private bool checkResource(int resource, int usedResource )
    {
        if (resource < usedResource)
        {
            return false;
        }
            return true;
    }
    public void setMinuzNum(int usedResource)
    {
        this.minuzNum = usedResource;
    }
    
    public GameObject setDeployUnit(UnitType unitType)
    {
        switch (unitType)
        {
            case UnitType.Troops:
                return troopsPrefab;
                break;
            case UnitType.ArmorTeam: 
                return armorPrefab;
                break;
            case UnitType.AirForce:
                return airPrefab;
                break;
            case UnitType.Missile:
                return missilePrefab;
                break;
        }
        return null;

    }
    public void Update()
    {
        if (minuzNum > 0)
        {
            if (checkResource(resourceNum, minuzNum))
            {
                isDeploying = true;
                resourceNum -= minuzNum;
                selectedUnit = GenerateUnit.GetUnit();
                Cursor.SetCursor(selectCursor, hotSpot, CursorMode.Auto);
                minuzNum = 0;
            }
        }

        if (Input.GetMouseButtonDown(0) && isDeploying)
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);

            // Combine all relevant layers: Terrain + Unit + Attack Point
            int combinedLayer = territoryLayer | unitLayer | apLayer;

            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, combinedLayer))
            {
                GameObject hitObj = hit.collider.gameObject;
                int hitLayer = hitObj.layer;

                // If we hit Terrain first → can deploy
                if (((1 << hitLayer) & territoryLayer.value) != 0)
                {
                    SelectedTarget = hitObj;
                    deployPlace = SelectedTarget.transform.position;
                    Instantiate(setDeployUnit(selectedUnit), deployPlace, Quaternion.identity);

                    Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
                    isDeploying = false;
                }

            }
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            resourceNum += 1000;
        }
    }

}

