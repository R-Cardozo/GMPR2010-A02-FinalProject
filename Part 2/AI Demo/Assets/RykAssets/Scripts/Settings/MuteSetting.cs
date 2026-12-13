using UnityEngine;
using UnityEngine.Audio;

public class MuteSetting : MonoBehaviour
{
    [SerializeField] private AudioMixer mainMixer;
    [SerializeField] private BoolVariable muted;
    [SerializeField] private FloatVariable volume;
    [SerializeField] private string volumeParameter = "MasterVolume";
    [SerializeField] private GameEvent audioSettingsChanged;

    private float previousVolume;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        Refresh();
    }

    public void Refresh()
    {
        float volumeInDecibels = Mathf.Log10(Mathf.Max(volume.Value, 0.0001f)) * 20f;
        mainMixer.SetFloat(volumeParameter, muted.Value ? -80f : volumeInDecibels);
    }

    public void SetMuted(bool value)
    {
        muted.Value = value;
        Refresh();

        audioSettingsChanged.Raise();
    }
}