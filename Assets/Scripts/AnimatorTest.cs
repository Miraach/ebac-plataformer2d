using UnityEngine;
using UnityEngine.InputSystem;

public class AnimatorTest : MonoBehaviour 
{
    public Animator animator;

    public Key keyToTrigger = Key.A;
    public Key keyToExit = Key.S;
    public string triggerToPlay = "Fly";

    private void OnValidate() 
    {
        if (animator == null) animator = GetComponent<Animator>();
    }

    void Update() 
    {
        if (Keyboard.current != null && Keyboard.current[keyToTrigger].wasPressedThisFrame) 
        {
            animator.SetBool(triggerToPlay, !animator.GetBool(triggerToPlay));
        }
    }
}