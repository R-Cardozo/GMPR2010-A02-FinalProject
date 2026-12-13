using System;
using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    // Data to save
    // [SerializeField] private StringVariable playerName;
    [SerializeField] private BoolVariable fullscreen;
    [SerializeField] private FloatVariable masterVolume;
    [SerializeField] private FloatVariable sfxVolume;
    [SerializeField] private FloatVariable musicVolume;
    [SerializeField] private FloatVariable ambienceVolume;
    [SerializeField] private BoolVariable muted;

    // File information
    [SerializeField] private GameEvent dataLoaded;
    [SerializeField] private string fileName = "save.json";
    private string SavePath => Path.Combine(Application.persistentDataPath, fileName);

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        Load();
    }

    public void Save()
    {
        SaveData data = new SaveData{
            // playerName = playerName.Value,
            fullscreen = fullscreen.Value,
            masterVolume = masterVolume.Value,
            sfxVolume = sfxVolume.Value,
            musicVolume = musicVolume.Value,
            ambienceVolume = ambienceVolume.Value,
            muted = muted.Value
        };

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(SavePath, json);
        Debug.Log("Saved Data To: " + SavePath);
    }

    public void Load()
    {
        SaveData data = null;

        if (File.Exists(SavePath))
        {
            try
            {
                data = JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath));
            }
            catch
            {
                Debug.LogWarning("Save File could not be read. Using default values.");
            }
        }

        if(data == null)
            data = new SaveData();
        
        // playerName.Value = data.playerName;
        fullscreen.Value = data.fullscreen;
        masterVolume.Value = data.masterVolume;
        sfxVolume.Value = data.sfxVolume;
        musicVolume.Value = data.musicVolume;
        ambienceVolume.Value = data.ambienceVolume;
        muted.Value = data.muted;

        dataLoaded.Raise();
    }
}