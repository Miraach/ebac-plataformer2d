using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class Player : MonoBehaviour {

    public Rigidbody2D myRigidbody;
    public Vector2 friction = new Vector2(.1f,0);

    public float speed = 5f;
    public float speedRun;

    public float forceJump = 10f;

    private float _currentSpeed;

    private void Update() {

        HandleJump();
        HandleMoviment();    
      
    }

      private void HandleMoviment() {

       if (Keyboard.current != null && Keyboard.current.leftCtrlKey.isPressed) {
           _currentSpeed = speedRun;
       } 
       else {
           _currentSpeed = speed;
       } 

       if (Keyboard.current == null) return;

       if (Keyboard.current.leftArrowKey.isPressed) {
           myRigidbody.linearVelocity = new Vector2(-_currentSpeed, myRigidbody.linearVelocity.y);
       }
       else if (Keyboard.current.rightArrowKey.isPressed) {
           myRigidbody.linearVelocity = new Vector2(_currentSpeed, myRigidbody.linearVelocity.y);
       }
       else {
           myRigidbody.linearVelocity = new Vector2(0, myRigidbody.linearVelocity.y);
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
        }
    }

}