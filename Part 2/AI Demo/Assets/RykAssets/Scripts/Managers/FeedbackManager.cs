using UnityEngine;
using Unity.Cinemachine;

public class FeedbackManager : MonoBehaviour
{
    [SerializeField] private VisualEvent[] vfxEvents;
    [SerializeField] private CameraShakeEvent cameraShakeEvent;
    [SerializeField] private CinemachineImpulseSource impulseSource; // Screen shake
    [SerializeField] private float destroyAfter = 3f; // Default time before destroying particle system

    private void OnEnable()
    {
        foreach(VisualEvent vfxEvent in vfxEvents)
            vfxEvent.Raised += Spawn;
        
        cameraShakeEvent.Raised += Shake;
    }

    private void OnDisable()
    {
        foreach(VisualEvent vfxEvent in vfxEvents)
            vfxEvent.Raised -= Spawn;
        
        cameraShakeEvent.Raised -= Shake;
    }

    private void Spawn(GameObject effect, Vector3 position, Quaternion rotation)
    {
        if(effect == null)
            return;
        
        GameObject spawnedEffect = Instantiate(effect, position, rotation, transform);
        
        Destroy(spawnedEffect, destroyAfter);
    }

    // Shake cinemachine camera
    public void Shake(float force)
    {
        impulseSource.GenerateImpulseWithForce(force);
    }
}