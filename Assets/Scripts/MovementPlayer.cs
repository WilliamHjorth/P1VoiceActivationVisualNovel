using UnityEngine;
using UnityEngine.InputSystem;

public class MovementPlayer : MonoBehaviour
{
    private Vector2 Movement;

    private Rigidbody2D myBody;
    [SerializeField] private int speed = 5;

    private void Awake()
    {
        myBody = GetComponent<Rigidbody2D>();
    }


    private void OnMovement(InputValue value)
        {
        Movement = value.Get<Vector2>();    

    }

    private void FixedUpdate()
    {
        myBody.linearVelocity = Movement * speed;
    }   


}
