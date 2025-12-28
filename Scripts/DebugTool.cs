using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DebugTool : MonoBehaviour
{
    public TextMeshProUGUI troopsScore;
    public TextMeshProUGUI armorScore;
    public TextMeshProUGUI airScore;
    public TextMeshProUGUI missileScore;

    public GameObject debugPannel;
    private bool active =false;

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.R) && !active)
        {
            debugPannel.SetActive(true);
            active = true;
        }
        else if (Input.GetKeyDown(KeyCode.R) && active) 
        {
            debugPannel.SetActive(false);
            active = false;
        }


    }
    public void setTroop(float score)
    {
        this.troopsScore.text = score.ToString("F5"); 
    }

    public void setArmor(float score)
    {
        this.armorScore.text = score.ToString("F5");
    }

    public void setAir(float score)
    {
        this.airScore.text = score.ToString("F5");
    }

    public void setMissile(float score)
    {
        this.missileScore.text = score.ToString("F5");
    }

}
