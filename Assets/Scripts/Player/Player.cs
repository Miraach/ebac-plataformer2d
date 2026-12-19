using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using DG.Tweening;
using System.Collections;
using System.Runtime.CompilerServices;

public class Player : MonoBehaviour {

    public Rigidbody2D myRigidbody;
    public HealthBase healthBase;

    [Header("Setup")]
    public SOPlayerSetup soPlayerSetup;


    //public Animator animator;

    private float _currentSpeed;
    private bool _isRunning = false;

    private Animator _currentPlayer;

    private void Awake() {
        
        if (healthBase != null) {
            healthBase.OnKill += OnPlayerKill;
        }

        _currentPlayer = Instantiate(soPlayerSetup.player, transform);

    }

    private void OnPlayerKill() {

        healthBase.OnKill -= OnPlayerKill;

        _currentPlayer.SetTrigger(soPlayerSetup.triggerDeath);
    }

    private void Update() {

        HandleJump();
        HandleMoviment();    
      
    }

    private void HandleMoviment() {

       if (Keyboard.current != null && Keyboard.current.leftCtrlKey.isPressed) {
           _currentSpeed = soPlayerSetup.speedRun;
           _currentPlayer.speed = 2;
       } 
       else {    
           _currentSpeed = soPlayerSetup.speed;
           _currentPlayer.speed = 1;
       } 

       if (Keyboard.current == null) return;

       if (Keyboard.current.leftArrowKey.isPressed) {

           myRigidbody.linearVelocity = new Vector2(-_currentSpeed, myRigidbody.linearVelocity.y);

           if(myRigidbody.transform.localScale.x != -1) {
              myRigidbody.transform.DOScaleX(-1, soPlayerSetup.playerSwipeDuration);
           }

           _currentPlayer.SetBool(soPlayerSetup.boolRun, true);
       }
       else if (Keyboard.current.rightArrowKey.isPressed) {

           myRigidbody.linearVelocity = new Vector2(_currentSpeed, myRigidbody.linearVelocity.y);

           if(myRigidbody.transform.localScale.x != 1) {
              myRigidbody.transform.DOScaleX(1, soPlayerSetup.playerSwipeDuration);        
           }

           _currentPlayer.SetBool(soPlayerSetup.boolRun, true);
       }
       else {
            _currentPlayer.SetBool(soPlayerSetup.boolRun, false);
       }

       if(myRigidbody.linearVelocity.x > 0) {
           myRigidbody.linearVelocity -= soPlayerSetup.friction; 
       }
       else if (myRigidbody.linearVelocity.x < 0) {
           myRigidbody.linearVelocity += soPlayerSetup.friction;
       }
    }

    private void HandleJump() {
        if (Keyboard.current == null) return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame) {
            myRigidbody.linearVelocity = new Vector2(myRigidbody.linearVelocity.x, soPlayerSetup.forceJump);
            myRigidbody.transform.localScale = Vector2.one;

            DOTween.Kill(myRigidbody.transform);

            HandleScaleJump();
        }
    }

    private void HandleScaleJump() {
        myRigidbody.transform.DOScaleY(soPlayerSetup.jumpScaleY, soPlayerSetup.animationDuration).SetLoops(2, LoopType.Yoyo).SetEase(soPlayerSetup.ease);
        myRigidbody.transform.DOScaleX(soPlayerSetup.jumpScaleX, soPlayerSetup.animationDuration).SetLoops(2, LoopType.Yoyo).SetEase(soPlayerSetup.ease);
    }

    public void DestroyMe() {
        Destroy(gameObject);
    }
}