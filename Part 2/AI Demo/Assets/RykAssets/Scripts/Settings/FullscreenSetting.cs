using UnityEngine;

public class FullscreenSetting : MonoBehaviour
{
    [SerializeField] private BoolVariable fullscreenData;

    private void Start()
    {   
        ApplyFullscreen();
    }

    public void ApplyFullscreen()
    {
        if (fullscreenData.Value)
        {
            Screen.SetResolution(
                Screen.currentResolution.width,
                Screen.currentResolution.height,
                FullScreenMode.FullScreenWindow
            );
        }
        else
        {
            Screen.SetResolution(
                1280,
                720,
                FullScreenMode.Windowed
            );
        }

        Debug.Log("Fullscreen Toggled: " + fullscreenData.Value);
    }
}
