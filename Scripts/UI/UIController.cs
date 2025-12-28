using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{

    //0 -> Main, 1 -> Free, 2 -> Lv_1, 3 -> Lv_2
    public GameObject settingPannel;
    public GameObject achievementPannel;
    public GameObject gameModePannel;
    public GameObject gameLvPannel;
    public GameObject freePlayPannel;

    public Slider slider;
    public TextMeshProUGUI terrainNum;
    public int sliderNum1;
    public int sliderNumTotal;

    public void Start()
    {
        // Set the min and max values of the slider
        slider.minValue = 5; 
        slider.maxValue = 10; 

        slider.value = 7; 

    }
    public void LoadScene(int sceneNum)
    {
        SceneManager.LoadScene(sceneNum);
    }

    public void ActivePannel(int pannelNum)
    {
        switch (pannelNum)
        {
            case 0: //Start Button
                gameModePannel.SetActive(true);
                break;

            case 1: //Campaign Button
                gameModePannel.SetActive(false);
                gameLvPannel.SetActive(true);
                break;

            case 2: //Game Lv Back Button
                gameLvPannel.SetActive(false);
                gameModePannel.SetActive(true);
                break;

            case 3: //Setting Button
                settingPannel.SetActive(true);
                break;

            case 4: //Setting Back Button
                settingPannel.SetActive(false);
                break;

            case 5: //Achievement Button
                achievementPannel.SetActive(true);
                break;

            case 6: //Achievement Back Button
                achievementPannel.SetActive(false);
                break;

            case 7: //Free Play Pannel Button
                gameModePannel.SetActive(false);
                freePlayPannel.SetActive(true);
                break;

            case 8://Free Play Back Button
                gameModePannel.SetActive(true);
                freePlayPannel.SetActive(false);
                break;

        }

    }

    public void OnSliderValueChanged(float value)
    {
        sliderNum1 = (int)slider.value;
        sliderNumTotal = sliderNum1 * sliderNum1;
        terrainNum.text = sliderNumTotal.ToString();


    }

    public void LoadFreePlayScene()
    {
        // Save the value to PlayerPrefs
        PlayerPrefs.SetInt("SliderNum1", sliderNum1); // Save the value
        PlayerPrefs.Save();
        SceneManager.LoadScene(1);
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game Requested"); 
        Application.Quit();              
    }
}
