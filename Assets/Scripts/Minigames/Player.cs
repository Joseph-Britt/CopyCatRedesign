using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour {


    [SerializeField] private float moveSpeed = 8f;
    [SerializeField][Range(0f, 1f)] private float inertia = 0.1f;
    [SerializeField] private bool horizontalMovementOnly = false;
    [SerializeField] private float jumpForce = 2.5f;
    [SerializeField] private float gravity = 10f;
    [SerializeField] private Spawner spawner;


    private Vector2 moveVector = Vector2.zero;
    private bool moving = false;
    private float jumpVector = 0f;
    private float baseHeight;
    private bool jumping = false;


    private void Update() {
        if (!moving) {
            if (moveVector.magnitude > 0.1f) {
                Vector2 slowedVector = Vector2.Lerp(moveVector, Vector2.zero, 1 / inertia * Time.deltaTime);
                moveVector.x = slowedVector.x;
                if (!horizontalMovementOnly) {
                    moveVector.y = slowedVector.y;
                }
            } else {
                moveVector.x = 0f;
                if (!horizontalMovementOnly) {
                    moveVector.y = 0f;
                }
            }
        }
        if (jumping) {
            moveVector.y = jumpVector;

            // Gravity
            if (jumpVector <= 0.5f * jumpForce) {
                // Coyote time
                jumpVector -= 0.3f * gravity * Time.deltaTime;
            } else {
                jumpVector -= gravity * Time.deltaTime;
            }

            if (jumpVector < 0f && transform.position.y + moveSpeed * Time.deltaTime * jumpVector <= baseHeight) {
                transform.position = new Vector3(transform.position.x, baseHeight, transform.position.z);
                jumpVector = 0f;
                moveVector.y = 0f;
                jumping = false;
            }
        }
        transform.position += moveSpeed * Time.deltaTime * new Vector3(moveVector.x, moveVector.y, 0f);
    }

    public void OnMove(InputAction.CallbackContext context) {
        if (context.phase == InputActionPhase.Performed) {
            moveVector = context.ReadValue<Vector2>();
            if (horizontalMovementOnly) {
                moveVector.y = 0f;
                moveVector.Normalize();
            }
            moving = true;
        }
        if (context.phase == InputActionPhase.Canceled) {
            moving = false;
        }
    }

    public void OnJump(InputAction.CallbackContext context) {
        if (context.phase == InputActionPhase.Performed && !jumping) {
            jumpVector = jumpForce;
            baseHeight = transform.position.y;
            jumping = true;
            Debug.Log("Jump");
        }
    }

    public void Damage() {
        Renderer renderer = GetComponentInChildren<Renderer>();
        if (renderer != null) {
            renderer.enabled = false;
        }
        spawner.Disable();
        StartCoroutine(GoToNextScene());
    }

    private IEnumerator GoToNextScene() {
        yield return new WaitForSeconds(1f);
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings) {
            SceneManager.LoadSceneAsync(nextSceneIndex);
        }
    }

}
