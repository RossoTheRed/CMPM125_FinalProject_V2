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
    public float day;
    public float currentPowerLevel;
    // public float scrapMetal;

    // Robot Data

}