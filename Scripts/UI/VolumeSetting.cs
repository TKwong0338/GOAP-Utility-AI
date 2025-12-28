using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSetting : MonoBehaviour
{
    public AudioMixer audioMixer; 
    public Slider musicSlider; 
    public Slider effectSlider; 

    public AudioSource audioBox; 
    public AudioClip buttonEffect; 
    public Button[] buttons; 

    private void Start()
    {

        if (PlayerPrefs.HasKey("Music Volume"))
        {
            LoadMVolume();
        }
        else
        {
            SetMusicVolume(); 
        }

        if (PlayerPrefs.HasKey("Effect Volume"))
        {
            LoadEVolume();
        }
        else
        {
            SetEffectVolume(); 
        }


        if (buttons != null)
        {
            foreach (Button button in buttons)
            {
                button.onClick.AddListener(PlaySoundEffect); 
            }
        }
    }


    void PlaySoundEffect()
    {
        audioBox.PlayOneShot(buttonEffect); 
    }


    public void SetMusicVolume()
    {
        float volume = musicSlider.value;
        audioMixer.SetFloat("Music", Mathf.Log10(volume) * 20); 
        PlayerPrefs.SetFloat("Music Volume", volume); 
    }


    public void SetEffectVolume()
    {
        float volume = effectSlider.value;
        audioMixer.SetFloat("Effect", Mathf.Log10(volume) * 20); 
        PlayerPrefs.SetFloat("Effect Volume", volume); 
    }

    public void LoadMVolume()
    {
        musicSlider.value = PlayerPrefs.GetFloat("Music Volume"); 
    }

    public void LoadEVolume()
    {
        effectSlider.value = PlayerPrefs.GetFloat("Effect Volume"); 
    }
}
