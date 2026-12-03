using System;
using UnityEngine;

[CreateAssetMenu(fileName = "AmbientEvent", menuName = "Scriptable Objects/AmbientEvent")]
[Serializable]
public class AmbientEvent : ScriptableObject
{
    [SerializeField] private AudioClip ambience;
    [SerializeField] private float chance;
    [SerializeField] private float volume;
    [SerializeField] private bool isLong;
    public AudioClip GetClip()
    {
        return ambience;
    }
    public float GetChance()
    {
        return chance;
    }
    public float GetVolume()
    {
        return volume;
    }
    public bool CheckIfLong()
    {
        return isLong;
    }
}
