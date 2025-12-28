using UnityEngine;
using UnityEngine.SceneManagement;

public class GameUIControl : MonoBehaviour
{
    //0 -> Main, 1 -> Free, 2 -> Lv_1, 3 -> Lv_2
    public GameObject settingPannel;
    public void LoadScene(int sceneNum)
    {
        SceneManager.LoadScene(sceneNum);
    }

    public void ActivePannel(bool open)
    {
        if (open)
        {
            settingPannel.SetActive(true);
        }
        else if (!open)
        {
            settingPannel.SetActive(false);
        }
    }
}
