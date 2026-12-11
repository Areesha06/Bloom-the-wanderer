using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    public AudioMixer mixer;
    public Slider musicSlider;
    public Slider sfxSlider;

    void OnEnable()
    {
        musicSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("MusicVol", 0.8f));
        sfxSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("SfxVol", 0.8f));
    }

    public void SetMusic(float v) { Apply("MusicVol", v); }
    public void SetSfx(float v)   { Apply("SfxVol", v); }

    void Apply(string key, float v)
    {
        mixer.SetFloat(key, Mathf.Log10(Mathf.Max(v, 0.0001f)) * 20f);
        PlayerPrefs.SetFloat(key, v);
        PlayerPrefs.Save();
    }
}