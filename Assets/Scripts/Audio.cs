using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class Audio : MonoBehaviour
{
    public AudioMixer mixer;
    public Slider musicSlider;
    public Slider soundSlider;

    public void SetMusic()
    {
        float volume = musicSlider.value;
        mixer.SetFloat("Music", volume);
    }

    public void SetSound()
    {
        float volume = soundSlider.value;
        mixer.SetFloat("Sound", volume);
    }
}
