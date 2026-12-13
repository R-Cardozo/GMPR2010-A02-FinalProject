using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsPanelUI : MonoBehaviour
{
    [Header("Data")]
    // [SerializeField] private StringVariable playerName;
    [SerializeField] private BoolVariable fullscreen;
    [SerializeField] private FloatVariable masterVolume;
    [SerializeField] private FloatVariable sfxVolume;
    [SerializeField] private FloatVariable musicVolume;
    [SerializeField] private FloatVariable ambienceVolume;
    [SerializeField] private BoolVariable muted;

    [Header("Controls")]
    // [SerializeField] private TMP_InputField nameField;
    [SerializeField] private Toggle fullscreenToggle;
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider ambienceVolumeSlider;
    [SerializeField] private Toggle muteToggle;

    private SaveManager saveManager;
    private MuteSetting muteSetting;

    private void Start()
    {
        saveManager = FindAnyObjectByType<SaveManager>(); // Reference manager from Menu scene
        muteSetting = FindAnyObjectByType<MuteSetting>(); // Reference manager from Menu scene
        Refresh();
        muteSetting.Refresh();
    }

    public void Refresh()
    {
        // nameField.SetTextWithoutNotify(playerName.Value);
        fullscreenToggle.SetIsOnWithoutNotify(fullscreen.Value);
        masterVolumeSlider.SetValueWithoutNotify(masterVolume.Value);
        sfxVolumeSlider.SetValueWithoutNotify(sfxVolume.Value);
        musicVolumeSlider.SetValueWithoutNotify(musicVolume.Value);
        ambienceVolumeSlider.SetValueWithoutNotify(ambienceVolume.Value);
        muteToggle.SetIsOnWithoutNotify(muted.Value);
    }

    public void Save()
    {
        saveManager.Save();
    }

    public void Load()
    {
        saveManager.Load();
        muteSetting.Refresh();
        Refresh();
    }

    // public void SetName(string value) => playerName.Value = value;
    public void SetFullscreen(bool value) => fullscreen.Value = value;
    public void SetMasterVolume(float value) => masterVolume.Value = value; // Replaced Mathf.RoundToInt(value) with value
    public void SetSfxVolume(float value) => sfxVolume.Value = value; // Replaced Mathf.RoundToInt(value) with value
    public void SetMusicVolume(float value) => musicVolume.Value = value; // Replaced Mathf.RoundToInt(value) with value
    public void SetAmbienceVolume(float value) => ambienceVolume.Value = value; // Replaced Mathf.RoundToInt(value) with value

    public void SetMuted(bool value)
    {
        muted.Value = value;
        muteSetting.SetMuted(value);
    }
}