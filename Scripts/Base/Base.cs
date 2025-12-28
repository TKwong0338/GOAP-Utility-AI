using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class Base : MonoBehaviour
{
    public static Base Instance;
    [SerializeField]
    private float baseHP;

    private Dictionary<AIunitType, float> unitDamages = new Dictionary<AIunitType, float>();
    [SerializeField]
    private bool isUnderAttack = false;
    private float totalDamage = 0f;

    public AIunitType type;
    private GOAPAgent agent;


    private void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        baseHP = 100000;
        agent = GameObject.FindWithTag("WSAI").GetComponent<GOAPAgent>();
        InvokeRepeating("ApplyDamage", 0f, 1f); 
    }
    void Update()
    {
        if (isUnderAttack)
        {
            CalculateDamage();
        }
        else
        {
            totalDamage = 0;  
        }
    }

    public void OnTriggerStay(Collider other)
    {
        AIUnit AIUnit = other.GetComponent<AIUnit>();
        type = AIUnit.type;
        if (AIUnit != null)
        {
            AIunitType unitType = AIUnit.GetAIUnitType();

            if (!unitDamages.ContainsKey(unitType))
            {
                unitDamages[unitType] = 0f;
            }

            unitDamages[unitType] += AIUnit.GetUnitDamage();  
            isUnderAttack = true;  
        }

        isUnderAttack = true;
        agent.worldState["baseUnderAttack"] = true;

    }
    private void CalculateDamage()
    {
        totalDamage = 0f;

        foreach (var damage in unitDamages.Values)
        {
            totalDamage += damage;  
        }

        unitDamages.Clear();
    }
    private void ApplyDamage()
    {
        if (isUnderAttack && totalDamage > 0f)
        {
            baseHP -= totalDamage;  

            if (baseHP <= 0)
            {
                Destroy(gameObject);  

                totalDamage = 0f;  
            }
        }

  
        if (unitDamages.Count == 0)
        {
            isUnderAttack = false;
        }
    }


}
