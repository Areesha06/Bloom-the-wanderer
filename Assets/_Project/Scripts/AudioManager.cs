using UnityEngine;
using UnityEngine.Audio;
using System.Collections.Generic;

//so we are using unity engine its audio features and also the dictionaries

public enum Sfx // ok so here were making a list of all the sound effects we'lll use in the game, we can add the audio in unity, but u have to put them here first
{Click,Jump,Blast, EnemyShoot, Hurt, Respawn, EnemyHit, EnemyDie,Pickup, ChestOpen,WrongCode, Clue, Door, Wizard, Potion, Cobweb,Plate, Solved, Light, InventoryOpen, Win, Defeat}

[System.Serializable] //this means we want to see audiomanager in unity inspector and edit it from there as well
public class SfxEntry
{
    public Sfx id; // so this basically store the name of the soyund effect
    public AudioClip clip; //and this stores opur audio clip
    [Range(0f, 1f)] public float volume = 1f; // this sets the volume of the effect bw 1 and 0, we can change it in unity inspexctor
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance; // create one shared Audiomanager instace cus we want audio in whole game
    public AudioMixer mixer; //the audiomixer in unity, allows us to control volume and music nd sfx
    public AudioMixerGroup musicGroup; //this is the music grp
    public AudioMixerGroup sfxGroup; //this is sound effects grp
    public AudioClip startMusic; //music were gonna play when game start
    public SfxEntry[] sfxList; //all sfx list an their clips
    private AudioSource musicSource; //this actually plays the music
    private AudioSource sfxSource; //and this plays the sfx
    private Dictionary<Sfx, SfxEntry> lookup = new Dictionary<Sfx, SfxEntry>(); //so this basically connect the sound effect to its audio clip and at what volume to play it

    void Awake()
    {Instance = this; // ok so this is for singleton pattern since we want one audiomanager in the game
        musicSource = gameObject.AddComponent<AudioSource>(); // this adds audioSource for music when the game start
        musicSource.loop = true; // we want music to loooop
        musicSource.playOnAwake = false; //this allows us to cntrol when to play what music
        musicSource.outputAudioMixerGroup = musicGroup; //audio mixer for music grp
        sfxSource = gameObject.AddComponent<AudioSource>(); // this adds audioSource for sfx when the game start
        sfxSource.playOnAwake = false; //this allows us to cntrol when to play what sfx
        sfxSource.outputAudioMixerGroup = sfxGroup; //audio mixer for sfx grp
        foreach (SfxEntry e in sfxList) //now we go thru all the sfxs
            if (e.clip != null) lookup[e.id] = e; //so if an sfx has an audio, add it to the dictioanry
    }

    void Start()
    {
        mixer.SetFloat("MusicVol", ToDb(PlayerPrefs.GetFloat("MusicVol", 0.8f))); // now this loads the saved music volume from last time, if not saved then use 0.8, todb means to decibels
        mixer.SetFloat("SfxVol", ToDb(PlayerPrefs.GetFloat("SfxVol", 0.8f))); //same for sfx
        if (startMusic!= null) PlayMusic(startMusic); //play start muic if theres audio for it
    }

    static float ToDb(float v) //now we converrt into decibels
    {return Mathf.Log10(Mathf.Max(v, 0.0001f))*20f;} // convert using this formula for audioMixer from linear vol to db

    public void PlayMusic(AudioClip clip) //to play the actual music
    {
        if (clip== null) return; // if no music clip then just return
        if (musicSource.clip== clip && musicSource.isPlaying) return; //so this stop the same music from restarting if it is already playing
        musicSource.clip =clip; //set the music clip to play
        musicSource.Play(); //play music using unity function
    }

    public static void PlaySfx(Sfx id) //same for sfx
    {
        if (Instance ==null) return; //if no clip then return
        if (Instance.lookup.TryGetValue(id, out SfxEntry e)) // so we check whether the requested sound effect exists in dict or not
            Instance.sfxSource.PlayOneShot(e.clip, e.volume); // if yes so play using its volume 
    }
}