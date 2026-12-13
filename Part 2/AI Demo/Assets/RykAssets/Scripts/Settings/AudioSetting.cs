using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioSetting : MonoBehaviour
{
    [SerializeField] private AudioMixer mainMixer;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private string volumeParameter = "MasterVolume";
    [SerializeField] private FloatVariable sliderData;
    [SerializeField] private BoolVariable muted;

    public void Start()
    {
        Refresh();
    }

    public void Refresh()
    {
        if(volumeSlider != null)
            volumeSlider.SetValueWithoutNotify(sliderData.Value);
        SetVolume(sliderData.Value);
    }

    public void SetVolume(float volume)
    {
        if(muted.Value)
            mainMixer.SetFloat(volumeParameter, -80f);
        else
            mainMixer.SetFloat(volumeParameter, Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20f); // Sets mixer channel to the float of slider
    }
}