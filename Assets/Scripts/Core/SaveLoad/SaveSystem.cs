using UnityEngine;
using System.IO;
using System.Runtime.Serialization;

public static class SaveSystem
{
    public enum SaveSlotNumber
    {
        Auto = 0,
        One = 1,
        Two = 2,
        Three = 3,
        Four = 4,
    }

    private static string savePath = Application.persistentDataPath;

    private static string MakePath(string fileName)
    {
        return($"{savePath}/{fileName}.save");
    }

    public static string MakeFileName(SaveSlotNumber slotNum)
    {
        return($"SaveData_{slotNum}");
    }

    public static void SaveData(GameSaveData data, string fileName)
    {
        DataContractSerializer formatter = new DataContractSerializer(typeof(GameSaveData));
        FileStream fileStream = new FileStream(MakePath(fileName), FileMode.Create);
        formatter.WriteObject(fileStream, data);
        fileStream.Close();
    }

    public static GameSaveData LoadData(SaveSlotNumber slotNumber)
    {
        return(LoadData(MakeFileName(slotNumber)));
    }

    public static GameSaveData LoadData(string fileName)
    {
        if (File.Exists(MakePath(fileName)) == false)
        {
            Debug.LogError($"Error loading file \"{fileName}\": Could not be found in {savePath}");
            return(null);
        }

        DataContractSerializer formatter = new DataContractSerializer(typeof(GameSaveData));
        FileStream fileStream = new FileStream(MakePath(fileName), FileMode.Open);

        GameSaveData data = formatter.ReadObject(fileStream) as GameSaveData;
        fileStream.Close();

        return(data);
    }
    public static bool DeleteData(string fileName)
    {
        string path = MakePath(fileName);
        if (File.Exists(path) == false)
        {
            Debug.LogError($"Error deleting file \"{fileName}\": Could not be found in {savePath}");
            return (false);
        }

        File.Delete(path);
        return(true);
    }

    /// <summary>
    /// Checks if the save file [fileName] exists and thus has data or not. Returns true if the slot doesn't exist.
    /// </summary>
    /// <param name="fileName"></param>
    /// <returns></returns>
    public static bool CheckSlotEmpty(string fileName)
    {
        return(!File.Exists(MakePath(fileName)));
    }

    public static float[] GetSerializeableVector(Vector3 vector)
    {
        float[] nums = new float[3];
        for (int i = 0; i < nums.Length; i++)
        {
            nums[i] = vector[i];
        }

        return(nums);
    }

    public static float[] GetSerializeableVector(Vector4 vector)
    {
        float[] nums = new float[4];
        for (int i = 0; i < nums.Length; i++)
        {
            nums[i] = vector[i];
        }

        return (nums);
    }
}
