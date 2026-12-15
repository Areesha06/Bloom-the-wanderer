using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    public AudioMixer mixer; // audiomixer that control games sound
    public Slider musicSlider; // slider used to control bg music volume
    public Slider sfxSlider; // slider used to control sound effects volume

    void OnEnable()
    {musicSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("MusicVol", 0.8f)); // load saved music volume and updates slider
        sfxSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("SfxVol", 0.8f)); // load saved sfx volume and updates slidr
    }
    public void SetMusic(float v) { Apply("MusicVol", v); } // called when music slider changes
    public void SetSfx(float v) { Apply("SfxVol", v); } // called when sfx slider changes
    void Apply(string key, float v)
    {mixer.SetFloat(key, Mathf.Log10(Mathf.Max(v, 0.0001f))*20f); // change volume in audiomixer, convert slir value into decbelss
        PlayerPrefs.SetFloat(key, v); // so this save new volume value using given key
        PlayerPrefs.Save(); // and save data so setting is keptt 
    }
}