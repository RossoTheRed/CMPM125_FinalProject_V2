using UnityEngine;
using UnityEngine.Audio;
using System;
using System.Collections;

public class AudioManager : MonoBehaviour
{
    // Singleton -------------------------------
    private static AudioManager _instance;

    public static AudioManager Instance { get { return _instance; } }
    [Header("Audio Library (Drag the Asset here)")]
    [SerializeField] private AudioLibrary audioLibrary;

    [Header("Mixer Groups")]
    [SerializeField] private AudioMixerGroup musicMixerGroup;
    [SerializeField] private AudioMixerGroup ambienceMixerGroup;
    [SerializeField] private AudioMixerGroup sfxMixerGroup;

    [Header("Music & Ambience")]
    [SerializeField] private AudioSource musicSourceA; 
    [SerializeField] private AudioSource musicSourceB;
    [SerializeField] private AudioSource ambienceSource;
    public enum SourceType // Acts as a thread for the source A and B for transitions
    {
        SOURCE_UNLOCK, // available
        SOURCE_LOCK, // absolutely no access
        SOURCE_A,
        SOURCE_B
    }
    public SourceType musicLock {get ; private set;}= SourceType.SOURCE_LOCK; // just think of this like a rwlock
    private IEnumerator fadeCoroutine;

    [Header("SFX Setup")]
    [SerializeField] private AudioSource sfxPoolSource; // single source for vfx which overlap
    [SerializeField] private AudioSource sfxTrackedPlayerSource; // single source for vfx which overlap
    [SerializeField] private AudioSource sfxTrackedEnemySource; // single source for vfx which overlap

    [Header("Short Procedural Events Setup")]
    [SerializeField] private AudioSource shortEventSource; // streamed short events, under 10 seconds
    [Header("Long Procedural Events Setup")]
    [SerializeField] private AudioSource longEventSource; // streamed long events
    //private bool isEventPlaying = false; // quick check for both event sources, if any are playing
    

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            Debug.LogWarning("Multiple AudioManager scripts. Bad!");
        }
        else
        {
            _instance = this;
        }

        musicSourceA.outputAudioMixerGroup = musicMixerGroup;
        musicSourceB.outputAudioMixerGroup = musicMixerGroup;
        ambienceSource.outputAudioMixerGroup = ambienceMixerGroup;
        sfxPoolSource.outputAudioMixerGroup = sfxMixerGroup;

    }

    public void OnUpdate()
    {
        if (musicLock == SourceType.SOURCE_LOCK)
        {
            if (Input.anyKeyDown || Input.GetMouseButtonDown(0))
            {
                musicLock = SourceType.SOURCE_LOCK;
                Debug.Log("Audio Unlocked!");
                
                // if there exists initial music in menu play here
                //PlayMusic(ambientMusic); 
            }
        }
    }
    // Singleton -------------------------------
    // --- Music (loop & crossfade) ---
    // Handles crossfades
    public void PlayMusic(AudioClip clip, float volume = 1f, float duration = 1f, bool loop = true)
    {
        if (musicLock == SourceType.SOURCE_LOCK || clip == null) return;

        if (musicSourceA.clip == clip || musicSourceB.clip == clip) return; 
        
        if (fadeCoroutine != null)
        {
            CoroutineManager.Instance.Stop(fadeCoroutine);
            fadeCoroutine = null;
        }

        AudioSource nextMusicSource;
        AudioSource currMusicSource;
        float startVolume;
        if (musicLock == SourceType.SOURCE_A)
        {
            nextMusicSource = musicSourceB;
            currMusicSource = musicSourceA;
            startVolume = musicSourceA.volume;
            musicLock = SourceType.SOURCE_B;
        }
        else if (musicLock == SourceType.SOURCE_B)
        {
            nextMusicSource = musicSourceA;
            currMusicSource = musicSourceB;
            startVolume = musicSourceB.volume;
            musicLock = SourceType.SOURCE_A;
        }
        else
        {
            nextMusicSource = musicSourceA;
            currMusicSource = musicSourceB;
            startVolume = 1f;
            musicLock = SourceType.SOURCE_A;
        }
        nextMusicSource.clip = clip;
        nextMusicSource.loop = loop;
        nextMusicSource.volume = 0f;
        
        fadeCoroutine = CrossfadeMusic(nextMusicSource, currMusicSource, startVolume, volume, duration);
        CoroutineManager.Instance.Run(fadeCoroutine);
    }

    public void StopMusic()
    {
        AudioSource currMusicSource;
        if (musicLock == SourceType.SOURCE_A)
        {
            currMusicSource = musicSourceA;
            musicLock = SourceType.SOURCE_UNLOCK;
        }
        else if (musicLock == SourceType.SOURCE_B)
        {
            currMusicSource = musicSourceB;
            musicLock = SourceType.SOURCE_UNLOCK;
        }
        else
        {
            currMusicSource = musicSourceA;
            musicLock = SourceType.SOURCE_UNLOCK;
        }
        if (currMusicSource.clip == null) return;
        
        currMusicSource.Stop();
    }

    // --- AMBIENCE (loop) ---
    public void PlayAmbience(AudioClip clip, float volume = 1f)
    {
        if (ambienceSource.clip == clip) return;
        ambienceSource.clip = clip;
        ambienceSource.loop = true;
        ambienceSource.volume = volume;
        ambienceSource.Play();
    }
    public void StopAmbience()
    {
        if (ambienceSource.clip == null) return;
        // add fade out
        ambienceSource.Stop();
    }
    // --- PlaySFX ---
    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;

        // multiple sounds to overlap on single audiosource
        sfxPoolSource.PlayOneShot(clip, volume);
    }

    // Strap this guy to the enemy
    public void PlayTrackedEnemySFX(AudioClip clip, float volume = 1f)
    {
        if (clip == null || sfxTrackedEnemySource.isPlaying) return;
        sfxTrackedEnemySource.spatialBlend = 1.0f;
        sfxTrackedEnemySource.clip = clip;
        sfxTrackedEnemySource.loop = false;
        sfxTrackedEnemySource.volume = volume;
        sfxTrackedEnemySource.Play();

        // basically just check if its still playing
    }
    private float _nextFootstepTime = 0;
    public void PlayTrackedPlayerSFX(AudioClip clip, float volume = 1f, float cooldown = 0.4f)
    {
        if (clip == null || sfxTrackedPlayerSource.isPlaying) return;
        if (Time.time < _nextFootstepTime) return;
        sfxTrackedPlayerSource.clip = clip;
        sfxTrackedPlayerSource.loop = false;
        sfxTrackedPlayerSource.volume = volume;
        sfxTrackedPlayerSource.Play();

        // basically just check if its still playing
        _nextFootstepTime = Time.time + cooldown;
    }

    // --- Ambienct Events --- (two different version, for placement around the map, or for stereo)
    public IEnumerator PlayShortAmbientEvent(AudioClip clip, float volume = 1f, Vector3? position = null)
    {
        if (clip == null) yield break;

        if (shortEventSource.isPlaying)
        {
            shortEventSource.Stop();
        }
        shortEventSource.clip = clip;
        
        if (position.HasValue)
        {
            shortEventSource.transform.position = (Vector3)position; 
            shortEventSource.spatialBlend = 1f;
            shortEventSource.transform.position = position.Value;
        }
        else shortEventSource.spatialBlend = 0f;


        shortEventSource.volume = volume;
        shortEventSource.loop = false;
        shortEventSource.Play();


        shortEventSource.PlayOneShot(clip, volume);

        // wwait a frame so isPlaying becomes true
        yield return null; 

        // wait until the audio finishes
        yield return new WaitUntil(() => shortEventSource.time >= clip.length - 0.1f);
    }
    public IEnumerator PlayLongAmbientEvent(AudioClip clip, float volume = 1f, Vector3? position = null) // spatial and non spatial handled
    {
        if (clip == null) yield break;

        if (longEventSource.isPlaying)
        {
            longEventSource.Stop();
        }
        longEventSource.clip = clip;

        if (position.HasValue)
        {
            longEventSource.transform.position = (Vector3)position;
            longEventSource.spatialBlend = 1f;
            longEventSource.transform.position = position.Value;
        }
        else longEventSource.spatialBlend = 0f;

        longEventSource.volume = 0f;
        longEventSource.loop = false;
        longEventSource.Play();

        fadeCoroutine = FadeInLongEvent(volume, 0.5f);
        CoroutineManager.Instance.Run(fadeCoroutine);

        // wwait a frame so isPlaying becomes true
        yield return null; 

        // wait until the audio finishes
        yield return new WaitUntil(() => longEventSource.time >= clip.length - 0.1f);

        
    }

    public void StopAmbientEvent()
    {
        if (longEventSource != null && longEventSource.isPlaying)
        {
            longEventSource.Stop();
        }
        if (shortEventSource != null && shortEventSource.isPlaying)
        {
            shortEventSource.Stop();
        }
    }

    // helper for fading in an event  (haven't run profiler, so could be expensive)
    private IEnumerator FadeInLongEvent(float targetVolume, float duration)
    {
        float timeElapsed = 0f;
        while (timeElapsed < duration)
        {
            timeElapsed += Time.deltaTime;
            longEventSource.volume = Mathf.Lerp(0f, targetVolume, timeElapsed / duration);
            yield return null; // next frame
        }
        longEventSource.volume = targetVolume;
        fadeCoroutine = null;
    }

    private IEnumerator CrossfadeMusic(AudioSource nextMusicSource, AudioSource currMusicSource,
    float startVolume, float targetVolume, 
    float duration)
    {
        nextMusicSource.Play();

        float timeElapsed = 0f;

        while (timeElapsed < duration)
        {
            timeElapsed += Time.deltaTime;
            float t = timeElapsed / duration;

            currMusicSource.volume = Mathf.Lerp(startVolume, 0f, t);
            nextMusicSource.volume = Mathf.Lerp(0f, targetVolume, t);
            
            yield return null;
        }

        currMusicSource.Stop();
        currMusicSource.volume = 1f; // reset 
        nextMusicSource.volume = targetVolume;

        
    }

    /*private IEnumerator WaitForAudioToFinish(AudioSource source, AudioClip clip, Action onComplete)
    {
        // wait a single frame to ensure the AudioSource actually started playing
        yield return null; 

        // source playing and not swapped
        while (source.isPlaying && source.clip == clip)
        {
            yield return null;
        }

        if (source.time >= clip.length - 0.1f) 
        {
            onComplete?.Invoke();
        }
    }*/

    // --- ACCESS CALLS ---
    public AudioLibrary GetAudioLibrary()
    {
        return audioLibrary;
    }
}