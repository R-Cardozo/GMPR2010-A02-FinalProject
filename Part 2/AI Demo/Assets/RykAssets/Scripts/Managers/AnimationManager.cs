using UnityEngine;

public class AnimationManager : MonoBehaviour
{
    [SerializeField] private AnimationEvent animationEvent;
    [SerializeField] private string animatorStateName;

    private void OnEnable()
    {
        if(animationEvent != null)
            animationEvent.Raised += PlayAnimation;
    }

    private void OnDisable()
    {
        if(animationEvent != null)
            animationEvent.Raised -= PlayAnimation;
    }

    private void PlayAnimation(Animator animator)
    {
        if(animator == null)
            return;
        
        animator.Play(animatorStateName);
    }

    public void SetStateName(string stateName)
    {
        animatorStateName = stateName;
    }
}