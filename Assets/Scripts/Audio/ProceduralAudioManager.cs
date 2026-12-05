using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System;
using UnityEngine;
using Unity.VisualScripting;
using NUnit.Framework;

public class ProceduralAmbientManager : MonoBehaviour
{    
    [Header("Audio")]
    [SerializeField] private string ambienceClipName;
    [SerializeField] private float ambienceVolume;
    [Header("Settings")]
    [SerializeField] private float initialStartDelay = 5.0f;
    [SerializeField] private float minResetSec = 10f;
    [SerializeField] private float maxResetSec = 20f;
    //[SerializeField] private float eventChance = 0.25f;
    //[SerializeField] private float roomSecRatio = 1.5f; // multiplied after roomResetRatio hit, to all min and max
    //[SerializeField] private int roomResetRatio = 2; // when ambience reset is changed and music is introduced
    [SerializeField] private float soundFadeSec = 30f; // seconds until ambience ends (NEVER USED)
    //[SerializeField] private int roomSoundFade = 3; // when ambience will start to end
    // Coroutine to keep an active loop
    private IEnumerator activeLoop;
    private IEnumerator activeFade;
    private System.Random audioRandom;
    private bool isRunning = false;
    private bool isFadeRunning = false;
    //private int currentRoom = 1;
    //private float secRatio = 1.0f;


    // keeps track of what ambient events have been played
    private float nextAmbientTime;
    private float randomResetSec = 0f;
    private float totalWeight = 0.0f;
    private bool hasBeenEnabled = false;
    // Audio Storage
    private List<AmbientEvent> ambientEvents;
    private void Awake()
    {
        // setup event action
        EventBus.Instance.Register(OnProceduralDone, EventBus.EventName.ProceduralDone);
    }
    
    // Calculates totalWeight and eventsNotEncoutnered
    private void Start()
    {
        AudioLibrary audioLibrary = AudioManager.Instance.GetAudioLibrary();
        //audioLibrary.shortProceduralClips.Count;
        
        string currSeed = null;
        if (GameManager.Instance.loadedSlot != SaveSystem.SaveSlotNumber.Auto && SaveSystem.LoadData(GameManager.Instance.loadedSlot).seed != null)
        {
            currSeed = SaveSystem.LoadData(GameManager.Instance.loadedSlot).seed; 
        }
        else if (GameManager.Instance.currentSeed != null)
        {
            currSeed = GameManager.Instance.currentSeed;
        }
        else
        {
            currSeed = GameManager.GenerateRandomString();
        }
        audioRandom = new System.Random(GameManager.StringToRandomInt(currSeed));
        Debug.Log($"Game Seed: {GameManager.Instance.currentSeed}");


        // Setup main ambiance
        AudioManager.Instance.PlayAmbience(audioLibrary.ambienceClips[ambienceClipName], ambienceVolume);
        
        int newCount = audioLibrary.shortProceduralClips.Count + audioLibrary.longProceduralClips.Count;
        ambientEvents = new List<AmbientEvent>(newCount);
        ambientEvents.AddRange(audioLibrary.shortProceduralClips);
        ambientEvents.AddRange(audioLibrary.longProceduralClips);
        ambientEvents.ForEach(ambientEvent => {totalWeight += ambientEvent.GetChance();});
        hasBeenEnabled = true;

        Debug.Log("ProceduralAmbientManager initialized");
    }

    // Positions must be given as 0,0,0 so 3d is enabled
    // The actual audio is placed as a child temporarily to a player at the position radius given
    // or set at the procedural audio manager
    /*private void SetupAsChild()
    {
        audioSource.volumeRolloff
    }*/
    

    // Helper Get functions
    public float GetMinResetSec()
    {
        return minResetSec;
    }
    public float GetMaxResetSec()
    {
        return maxResetSec;
    }

    /// Start Actions
    public void OnProceduralDone()
    {
        StartLoop();
        
    }

    /// Foundation for audio coroutines
    
    public void StartLoop()
    {
        if (isRunning) return;
        
        isRunning = true;
        activeLoop = AudioLoop();
        CoroutineManager.Instance.Run(activeLoop);
        //Debug.Log("Start Audio Loop");
    }
    public void StartFade()
    {
        if (isFadeRunning) return;
        
        isFadeRunning = true;
        activeFade = AudioFade();
        CoroutineManager.Instance.Run(activeFade);
    }
    public void StopLoop()
    {
        if (!isRunning  || CoroutineManager.Instance == null) return;

        CoroutineManager.Instance.Stop(activeLoop);
        activeLoop = null;
        isRunning = false;
    }
    public void StopFade()
    {
        if (!isFadeRunning || CoroutineManager.Instance == null) return;

        CoroutineManager.Instance.Stop(activeFade);
        activeFade = null;
        isFadeRunning = false;
    }
    public void OnEnable()
    {
        if (hasBeenEnabled == true) return;
        if (AudioManager.Instance == null) return;
        AudioLibrary audioLibrary = AudioManager.Instance.GetAudioLibrary();
        //audioLibrary.shortProceduralClips.Count;
        
        string currSeed = null;
        if (GameManager.Instance.loadedSlot != SaveSystem.SaveSlotNumber.Auto && SaveSystem.LoadData(GameManager.Instance.loadedSlot).seed != null)
        {
            currSeed = SaveSystem.LoadData(GameManager.Instance.loadedSlot).seed; 
        }
        else if (GameManager.Instance.currentSeed != null)
        {
            currSeed = GameManager.Instance.currentSeed;
        }
        else
        {
            currSeed = GameManager.GenerateRandomString();
        }
        audioRandom = new System.Random(GameManager.StringToRandomInt(currSeed));
        Debug.Log($"Game Seed: {GameManager.Instance.currentSeed}");


        // Setup main ambiance
        AudioManager.Instance.PlayAmbience(audioLibrary.ambienceClips[ambienceClipName], ambienceVolume);
        
        int newCount = audioLibrary.shortProceduralClips.Count + audioLibrary.longProceduralClips.Count;
        ambientEvents = new List<AmbientEvent>(newCount);
        ambientEvents.AddRange(audioLibrary.shortProceduralClips);
        ambientEvents.AddRange(audioLibrary.longProceduralClips);
        ambientEvents.ForEach(ambientEvent => {totalWeight += ambientEvent.GetChance();});
        hasBeenEnabled = false;
        Debug.Log("ProceduralAmbientManager restarted");
    }
    public void OnDisable()
    {
        //Debug.Log("Stop Audio Loop");
        AudioManager.Instance.StopAmbience();
        AudioManager.Instance.StopMusic();
        AudioManager.Instance.StopAmbientEvent();
        EventBus.Instance.Deregister(OnProceduralDone, EventBus.EventName.ProceduralDone);

        StopLoop();
        StopFade();

        hasBeenEnabled = false;
    }

    // Audioloop
    // Keeps track of audio, and when to play the next sound
    private IEnumerator AudioLoop()
    {
        yield return new WaitForSeconds(initialStartDelay);
        //Debug.Log("Audio Loop Initial Delay Finished");
        while (isRunning)
        {
            ////Debug.Log("AudioLoop Restart");
            AmbientEvent nextEvent = ProceduralAmbientGenerator((float)audioRandom.NextDouble(), (float)audioRandom.NextDouble());
            float relativeVolume = nextEvent.GetVolume(); // NOTE: Find out if there exists settings, what this should be
            //Debug.Log($"Proc Audio Manager: Ambient Play {nextEvent.GetClip()}");
            if (nextEvent.CheckIfLong())
            {
                yield return AudioManager.Instance.PlayLongAmbientEvent(nextEvent.GetClip(), relativeVolume);
            }
            else
            {
                yield return AudioManager.Instance.PlayShortAmbientEvent(nextEvent.GetClip(), relativeVolume);
            }
            //Debug.Log($"Proc Audio Manager: Ambient Done");

            // Unity's Random.Range is inclusive for floats
            randomResetSec = minResetSec + (float)audioRandom.NextDouble() * (maxResetSec - minResetSec);
            nextAmbientTime = Time.time + randomResetSec;

            // natively respect Time.timeScale (for pause game)
            yield return new WaitForSeconds(randomResetSec);

        }
        
    }



    /// Procedural Generation
    // each float given is between 0-1
    public AmbientEvent ProceduralAmbientGenerator(float resetSec, float ambientValue)
    {
        randomResetSec = minResetSec + (resetSec * (maxResetSec - minResetSec));
        return GenerateAmbientEvent(ambientValue);

    }


    /*private AmbientEvent GenerateAmbientEvent(float ambientValue)
    {
        if (eventsNotEncountered.Count == 0) return GenerateAmbientEnvironment(ambientValue);
        
        int[] availableIndices = eventsNotEncountered.ToArray();

        int scaledAmbientIndex = Mathf.Min(Mathf.FloorToInt(ambientValue * availableIndices.Length), availableIndices.Length - 1);
    
        int chosenEventId = availableIndices[scaledAmbientIndex];
        eventsNotEncountered.Remove(chosenEventId);
        return FmodEvents.Instance.ambientEvents[scaledAmbientIndex];
    }*/

    private AmbientEvent GenerateAmbientEvent(float ambientValue)
    {
        //AudioLibrary audioLibrary = AudioManager.Instance.GetAudioLibrary();

        if (ambientEvents == null || ambientEvents.Count == 0) throw new Exception("GenerateAmbientEnvironment: Missing ambient environments");
        // av = 0-1    total weight = 2.3
        // av0.7 * 2.3 = 1.61
        // 1.61 - 0.3 = 1.31
        float scaledAmbientValue = ambientValue * totalWeight;

        foreach(AmbientEvent ambientEvent in ambientEvents)
        { 
            float currChance = ambientEvent.GetChance();
            if (scaledAmbientValue < currChance) return ambientEvent;
            scaledAmbientValue -= currChance;
            //Debug.Log(scaledAmbientValue);
        }
    
        return ambientEvents[^1];
    }
    
    /// Actions
    /*
    // CutsceneEnd is called when the cutscene ends and it is now safe to play more ambience
    public void CutsceneEnd()
    {
        FmodEvents.Instance.ambientEnvironments.ForEach(environment => { totalWeight += environment.GetChance(); });
        StartLoop();
        
    }
    public void RoomMove()
    {
        currentRoom+=1;

        if (currentRoom == roomResetRatio - 1) 
        {
            music.start();
            music.release();
        }
        if (currentRoom == roomResetRatio) 
        {
            secRatio = roomSecRatio;
        }
        
        if (currentRoom == roomSoundFade) StartFade();
    }
    */

    private IEnumerator AudioFade()
    {
        yield return new WaitForSeconds(soundFadeSec);

        yield return new WaitUntil(() => Time.time >= (nextAmbientTime - 1f));
        
        //Debug.Log("1 second left! Fading now...");

        StopLoop();
        StopFade();
        EventBus.Instance.Deregister(OnProceduralDone, EventBus.EventName.ProceduralDone);

    }
}
