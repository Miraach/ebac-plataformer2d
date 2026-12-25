using DG.Tweening;
using UnityEngine;

[CreateAssetMenu]

public class SOPlayerSetup : ScriptableObject
{

    public Animator player; 
    public SOString soStringName;

    [Header("Speed setup")]
    public Vector2 friction = new Vector2(.1f,0);
    public float speed = 5f;
    public float speedRun;
    public float forceJump = 10f;

    [Header("Animation setup")]
    public float jumpScaleY = 1.5f;
    public float jumpScaleX = 0.7f;
    public float animationDuration = .3f;
    public Ease ease = Ease.OutBack;

    [Header("Animetion player")]
    public string boolRun = "Run";
    public string triggerDeath = "Death";
    public float playerSwipeDuration = .1f;
}
 