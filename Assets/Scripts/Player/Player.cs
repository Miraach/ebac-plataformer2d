using UnityEngine;
using UnityEngine.InputSystem; 

public class Player : MonoBehaviour {

    public Rigidbody2D myRigidbody;
    public Vector2 velocity;
    public float speed = 5f;

    private void Update() {

        if (Keyboard.current == null) return;

        if (Keyboard.current.leftArrowKey.isPressed) {
            myRigidbody.linearVelocity = new Vector2(-speed, myRigidbody.linearVelocity.y);
        }
        else if (Keyboard.current.rightArrowKey.isPressed) {
            myRigidbody.linearVelocity = new Vector2(+speed, myRigidbody.linearVelocity.y);
        }
        else {
            myRigidbody.linearVelocity = new Vector2(0, myRigidbody.linearVelocity.y);
        }
    }
}