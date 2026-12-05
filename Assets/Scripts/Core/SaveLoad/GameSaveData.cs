using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GameSaveData
{
    public string date;

    // Player Data
    public float playtime;
    public int hp;

    // Character Data
    public float currentMaxStamina;
    public float[] position;
    public float[] rotation;
    public string seed;

    // Facility Data
    public int day;
    public float currentPowerLevel;
    public List<Transform> powerGeneratorTransforms; // positions 
    public List<bool> powerGeneratorFunctional;// active or not
    public int daysOfPositivePower;
    // public float scrapMetal;

    // Robot Data

}