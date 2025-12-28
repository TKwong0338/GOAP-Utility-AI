using UnityEngine;

public class TargetSelector3D : MonoBehaviour
{
    public GameObject SelectedTarget;
    public TerrainType SelectedTerrain;
    public WeatherType SelectedWeather;
    public DefendType[] SelectedDefendType;

    public Texture2D selectCursor;
    public Vector2 hotSpot = Vector2.zero;

    public GameObject WSAI;
    private Calculation calculation;
    private GOAPAgent agent;

    private bool isSelecting = false;
    private Camera cam;

    public AIunitType SelectedAIunitType;

    void Start()
    {
        cam = Camera.main;
        WSAI = GameObject.FindWithTag("WSAI");
        calculation = WSAI.GetComponent<Calculation>();
        agent = WSAI.GetComponent<GOAPAgent>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            isSelecting = !isSelecting;

            // Change cursor
            Cursor.SetCursor(isSelecting ? selectCursor : null, hotSpot, CursorMode.Auto);
        }

        if (!isSelecting) return;

        // Click to pick the attack point
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);

            // Define a layer mask to include both the terrain and weather layers
            int layerMask = LayerMask.GetMask("Terrain", "Weather", "Attack Point"); // Add your terrain and weather layers here

            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, layerMask))
            {
                SelectedTarget = hit.collider.gameObject;
                APTerrainDettector detector = SelectedTarget.GetComponent<APTerrainDettector>();
                if (detector != null)
                {
                    SelectedTerrain = detector.currentTerrain;
                    SelectedWeather = detector.currentWeather;
                    SelectedDefendType = detector.currentDefend;

                    calculation.CurrentAttackPoint = SelectedTarget.transform;
                    calculation.SelectBestUnit(SelectedTerrain, SelectedWeather, SelectedDefendType);


                    agent.StartAttackPlan();
                }


                // Exit selection mode
                isSelecting = false;
                Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
            }
        }

        if (Input.GetMouseButtonDown(1))
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            int layerMask = LayerMask.GetMask("Base");

            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, layerMask))
            {
                SelectedTarget = hit.collider.gameObject;
            Base detector = SelectedTarget.GetComponent<Base>();
            if (detector != null)
            {
                SelectedAIunitType = detector.type;
                    if (SelectedAIunitType != AIunitType.None)
                    {
                        calculation.SelectBestDefender(SelectedAIunitType);
                        agent.StartDefendPlan();
                    }
                    else if(SelectedAIunitType == AIunitType.None)
                    {
                        return;
                    }
                }
            }
            // Exit selection mode
            isSelecting = false;
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        }
    }
}
