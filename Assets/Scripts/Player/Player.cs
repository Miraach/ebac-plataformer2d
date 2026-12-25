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


    [Header("Jump Collision Check")]
    public Collider2D collider2D;
    public LayerMask groundLayer;
    public float distToGround;
    public float spaceToGround = .1f;
    public ParticleSystem jumpVFX;


    private void Awake() {
        
        if (healthBase != null) {
            healthBase.OnKill += OnPlayerKill;
        }

        _currentPlayer = Instantiate(soPlayerSetup.player, transform);

        if (collider2D != null) {
            distToGround = collider2D.bounds.extents.y;
        }
    }

    private bool isGrounded() {

    float rayDistance = distToGround + spaceToGround;
    Vector2 origin = collider2D != null
        ? new Vector2(collider2D.bounds.center.x, collider2D.bounds.min.y - 0.02f)
        : (Vector2)transform.position;

    RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, spaceToGround + 0.05f, groundLayer);
    Debug.DrawRay(origin, Vector2.down * (spaceToGround + 0.05f), hit.collider != null ? Color.green : Color.magenta);

    return hit.collider != null;
}


    private void OnPlayerKill() {

        healthBase.OnKill -= OnPlayerKill;

        _currentPlayer.SetTrigger(soPlayerSetup.triggerDeath);
    }

    private void Update() {

        isGrounded();
        HandleJump();
        HandleMoviment();    
      
    }

    private void HandleMoviment() {
    if (Keyboard.current == null) return;

    if (Keyboard.current.leftCtrlKey.isPressed) {
        _currentSpeed = soPlayerSetup.speedRun;
        _currentPlayer.speed = 2;
    }
    else {
        _currentSpeed = soPlayerSetup.speed;
        _currentPlayer.speed = 1;
    }

    float vx = myRigidbody.linearVelocity.x;
    float vy = myRigidbody.linearVelocity.y;

    if (Keyboard.current.leftArrowKey.isPressed) {
        vx = -_currentSpeed;

        if (myRigidbody.transform.localScale.x != -1) {
            myRigidbody.transform.DOScaleX(-1, soPlayerSetup.playerSwipeDuration);
        }

        _currentPlayer.SetBool(soPlayerSetup.boolRun, true);
    }
    else if (Keyboard.current.rightArrowKey.isPressed) {
        vx = _currentSpeed;

        if (myRigidbody.transform.localScale.x != 1) {
            myRigidbody.transform.DOScaleX(1, soPlayerSetup.playerSwipeDuration);
        }

        _currentPlayer.SetBool(soPlayerSetup.boolRun, true);
    }
    else {
        _currentPlayer.SetBool(soPlayerSetup.boolRun, false);

        vx = 0f;
    }

    myRigidbody.linearVelocity = new Vector2(vx, vy);
}

    private void HandleJump() {

        if (Keyboard.current == null) return;
    
        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded()) {
        myRigidbody.linearVelocity = new Vector2(myRigidbody.linearVelocity.x, soPlayerSetup.forceJump);
        myRigidbody.transform.localScale = Vector2.one;

        DOTween.Kill(myRigidbody.transform);

        HandleScaleJump();
        PlayJumpVFX();
    }
}


    private void PlayJumpVFX() {

        VFXManager.Instance.PlayVFXByType(VFXManager.VFXType.JUMP, transform.position);
        //if (jumpVFX != null) jumpVFX.Play();
    }


    private void HandleScaleJump() {
        myRigidbody.transform.DOScaleY(soPlayerSetup.jumpScaleY, soPlayerSetup.animationDuration).SetLoops(2, LoopType.Yoyo).SetEase(soPlayerSetup.ease);
        myRigidbody.transform.DOScaleX(soPlayerSetup.jumpScaleX, soPlayerSetup.animationDuration).SetLoops(2, LoopType.Yoyo).SetEase(soPlayerSetup.ease);
    }

    public void DestroyMe() {
        Destroy(gameObject);
    }
}