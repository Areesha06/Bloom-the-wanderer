using UnityEngine;
using UnityEngine.Audio;
using System.Collections.Generic;

public enum Sfx
{
    Click, Jump, Blast, EnemyShoot, Hurt, Respawn, EnemyHit, EnemyDie,
    Pickup, ChestOpen, WrongCode, Clue, Door, Wizard, Potion, Cobweb,
    Plate, Solved, Light, InventoryOpen, Win, Defeat
}

[System.Serializable]
public class SfxEntry
{
    public Sfx id;
    public AudioClip clip;
    [Range(0f, 1f)] public float volume = 1f;
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioMixer mixer;
    public AudioMixerGroup musicGroup;
    public AudioMixerGroup sfxGroup;
    public AudioClip startMusic;
    public SfxEntry[] sfxList;

    private AudioSource musicSource;
    private AudioSource sfxSource;
    private Dictionary<Sfx, SfxEntry> lookup = new Dictionary<Sfx, SfxEntry>();

    void Awake()
    {
        Instance = this;

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.outputAudioMixerGroup = musicGroup;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.outputAudioMixerGroup = sfxGroup;

        foreach (SfxEntry e in sfxList)
            if (e.clip != null) lookup[e.id] = e;
    }

    void Start()
    {
        mixer.SetFloat("MusicVol", ToDb(PlayerPrefs.GetFloat("MusicVol", 0.8f)));
        mixer.SetFloat("SfxVol", ToDb(PlayerPrefs.GetFloat("SfxVol", 0.8f)));
        if (startMusic != null) PlayMusic(startMusic);
    }

    static float ToDb(float v) { return Mathf.Log10(Mathf.Max(v, 0.0001f)) * 20f; }

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null) return;
        if (musicSource.clip == clip && musicSource.isPlaying) return;
        musicSource.clip = clip;
        musicSource.Play();
    }

    public static void PlaySfx(Sfx id)
    {
        if (Instance == null) return;
        if (Instance.lookup.TryGetValue(id, out SfxEntry e))
            Instance.sfxSource.PlayOneShot(e.clip, e.volume);
    }
}