using System;
using System.Collections.Generic;
using UnityEngine;

// NOTE: Not sure on this, its not very modular, but I was low on time - chris
[CreateAssetMenu(fileName = "AudioLibrary", menuName = "Audio/Audio Library")]
[Serializable]
public class AudioLibrary : ScriptableObject
{
    [Header("Music Tracks")]
    [SerializeField] public Dictionary<string, AudioClip> musicClips;

    [Header("Ambience")]
    [SerializeField] public Dictionary<string, AudioClip> ambienceClips;

    [Header("Short SFX")]
    [SerializeField] public Dictionary<string, AudioClip> sfxClips;

   
    [Header("Short Procedural Events")]
    [SerializeField] public List<AmbientEvent> shortProceduralClips;

    [Header("Long Procedural Events (10-30s)")]
    [SerializeField] public List<AmbientEvent> longProceduralClips;
}