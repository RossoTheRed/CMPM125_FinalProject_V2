using System;
using System.Collections.Generic;
using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    /* To do:
     * Find a way to make the settings type flexible
     *  I.e. Make the dictionary preserve type when reading from the JSON so that GetSetting() and SetSetting()
     *  can return usefully typed values instead of just strings.
     */
    private static SettingsManager _instance;

    public static SettingsManager Instance { get { return _instance; } }

    [SerializeField] TextAsset settingsJson;
    [SerializeField] Dictionary<string, string> defaultSettings;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            _instance = this;
            DontDestroyOnLoad(this);
        }
    }

    void TryInitializePrefs()
    {
        foreach (string key in defaultSettings.Keys)
        {
            if (PlayerPrefs.HasKey(key) == false)
            {
                PlayerPrefs.SetString(key, defaultSettings[key]);
            }
        }

        PlayerPrefs.Save();
    }

    /// <summary>
    /// Sets the PlayerPrefs value and changes the settings JSON.
    /// Only accepts strings so cast your value as such.
    /// </summary>
    public void ChangeSetting(string prefName, string newValue) 
    {
        if (PlayerPrefs.HasKey(prefName) == false)
        {
            Debug.LogError($"\"{prefName}\" is not a valid player setting!");
            return;
        }

        PlayerPrefs.SetString(prefName, newValue);
    }

    public void ChangeSetting(string prefName, int newValue)
    {
        if (PlayerPrefs.HasKey(prefName) == false)
        {
            Debug.LogError($"\"{prefName}\" is not a valid player setting!");
            return;
        }

        PlayerPrefs.SetInt(prefName, newValue);
    }

    public void ChangeSetting(string prefName, float newValue)
    {
        if (PlayerPrefs.HasKey(prefName) == false)
        {
            Debug.LogError($"\"{prefName}\" is not a valid player setting!");
            return;
        }

        PlayerPrefs.SetFloat(prefName, newValue);
    }

    /// <summary>
    /// Gets the value associated with this player preference.
    /// Will always return a string so you will have to cast it to the type you want.
    /// </summary>
    public string GetSetting(string prefName)
    {
        if (PlayerPrefs.HasKey(prefName))
        {
            return(PlayerPrefs.GetString(prefName));
        } else
        {
            return(null);
        }
    }

}
