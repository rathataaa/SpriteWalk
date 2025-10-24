using UnityEngine;
using UnityEngine.InputSystem;
public class playerController : MonoBehaviour
{

    private Vector2 movement;
    private Rigidbody2D myBody;
    private Animator myanimator;
    [SerializeField] private int speed = 5;

    private void Awake()
    {
        myBody = GetComponent<Rigidbody2D>();
        myanimator = GetComponent<Animator>();
    }

    private void OnMovement(InputValue value)
    {
        movement = value.Get<Vector2>();

        if (movement.x != 0 || movement.y != 0)
        {
            myanimator.SetFloat("x", movement.x);
            myanimator.SetFloat("y", movement.y);
            myanimator.SetBool("isWalking", true);
        }
        else
        {
            myanimator.SetBool("isWalking", false);
        }
    }

    private void FixedUpdate()
    {
        myBody.linearVelocity = movement * speed;
    }
}

