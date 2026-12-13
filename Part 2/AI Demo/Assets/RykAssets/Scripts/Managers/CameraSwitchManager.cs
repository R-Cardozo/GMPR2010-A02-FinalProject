using UnityEngine;

public class CameraSwitchManager : MonoBehaviour
{
    [SerializeField] private CameraSwitchEvent cameraSwitchEvent;

    [Header("Cameras")]
    [SerializeField] private GameObject[] cameras;

    private GameObject currentCamera;

    private void OnEnable()
    {
        cameraSwitchEvent.Raised += SwitchCamera;
    }

    private void OnDisable()
    {
        cameraSwitchEvent.Raised -= SwitchCamera;
    }

    private void SwitchCamera(GameObject newCamera)
    {
        if(newCamera == null)
        {
            ReturnToPreviousCamera();
            return;
        }

        // Remember currently active camera
        foreach(GameObject camera in cameras)
        {
            if (camera.activeSelf)
            {
                currentCamera = camera;
                break;
            }
        }

        // Match position and rotation of current camera
        if(currentCamera != null)
        {
            // Matches what the player sees
            newCamera.transform.SetPositionAndRotation(
                Camera.main.transform.position,
                Camera.main.transform.rotation
            );
        }

        // Switch to new camera
        foreach(GameObject camera in cameras)
            camera.SetActive(false);

        newCamera.SetActive(true);
    }

    private void ReturnToPreviousCamera()
    {
        if(currentCamera == null)
            return;
        
        foreach(GameObject camera in cameras)
            camera.SetActive(false);
        
        currentCamera.SetActive(true);
        currentCamera = null;
    }
}