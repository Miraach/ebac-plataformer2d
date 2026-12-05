using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using DG.Tweening;
using System.Collections;
using System.Runtime.CompilerServices;

public class Player : MonoBehaviour {

    public Rigidbody2D myRigidbody;
    public HealthBase healthBase;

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
    public Animator animator;
    public float playerSwipeDuration = .1f;

    private float _currentSpeed;
    private bool _isRunning = false;

    private void Awake() {
        
        if (healthBase != null) {
            healthBase.OnKill += OnPlayerKill;
        }
    }

    private void OnPlayerKill() {

        healthBase.OnKill -= OnPlayerKill;

        animator.SetTrigger(triggerDeath);
    }

    private void Update() {

        HandleJump();
        HandleMoviment();    
      
    }

    private void HandleMoviment() {

       if (Keyboard.current != null && Keyboard.current.leftCtrlKey.isPressed) {
           _currentSpeed = speedRun;
           animator.speed = 2;
       } 
       else {    
           _currentSpeed = speed;
           animator.speed = 1;
       } 

       if (Keyboard.current == null) return;

       if (Keyboard.current.leftArrowKey.isPressed) {

           myRigidbody.linearVelocity = new Vector2(-_currentSpeed, myRigidbody.linearVelocity.y);

           if(myRigidbody.transform.localScale.x != -1) {
              myRigidbody.transform.DOScaleX(-1, playerSwipeDuration);
           }

           animator.SetBool(boolRun, true);
       }
       else if (Keyboard.current.rightArrowKey.isPressed) {

           myRigidbody.linearVelocity = new Vector2(_currentSpeed, myRigidbody.linearVelocity.y);

           if(myRigidbody.transform.localScale.x != 1) {
              myRigidbody.transform.DOScaleX(1, playerSwipeDuration);        
           }

           animator.SetBool(boolRun, true);
       }
       else {
            animator.SetBool(boolRun, false);
       }

       if(myRigidbody.linearVelocity.x > 0) {
           myRigidbody.linearVelocity -= friction; 
       }
       else if (myRigidbody.linearVelocity.x < 0) {
           myRigidbody.linearVelocity += friction;
       }
    }

    private void HandleJump() {
        if (Keyboard.current == null) return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame) {
            myRigidbody.linearVelocity = new Vector2(myRigidbody.linearVelocity.x, forceJump);
            myRigidbody.transform.localScale = Vector2.one;

            DOTween.Kill(myRigidbody.transform);

            HandleScaleJump();
        }
    }

    private void HandleScaleJump() {
        myRigidbody.transform.DOScaleY(jumpScaleY, animationDuration).SetLoops(2, LoopType.Yoyo).SetEase(ease);
        myRigidbody.transform.DOScaleX(jumpScaleX, animationDuration).SetLoops(2, LoopType.Yoyo).SetEase(ease);
    }

    public void DestroyMe() {
        Destroy(gameObject);
    }
}