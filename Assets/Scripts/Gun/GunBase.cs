using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class GunBase : MonoBehaviour {

    public ProjectileBase prefabProjectile;

    public Transform positionToShoot;
    public float timeBetweenShoot = .3f;
    public Transform playerSideReference;

    private Coroutine _currentCoroutine;

    private void Update() {
        
        if (Keyboard.current.sKey.wasPressedThisFrame){
            _currentCoroutine = StartCoroutine(StartShoot());
        }

        else if (Keyboard.current.sKey.wasReleasedThisFrame) {

            if (_currentCoroutine != null) StopCoroutine(_currentCoroutine);

        }
    }

    IEnumerator StartShoot() {

        while(true) {
            Shoot();
            yield return new WaitForSeconds(timeBetweenShoot);
        }
    }

    private void Shoot() {

        var projectile = Instantiate(prefabProjectile);
        projectile.transform.position = positionToShoot.position;
        projectile.side = playerSideReference.transform.localScale.x;
    }

    private void Awake() {
        playerSideReference = GetComponentInParent<Player>().gameObject.transform;
    }
}
