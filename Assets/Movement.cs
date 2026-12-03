using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    public InputAction movement;
    public InputAction jumpAction;
    CharacterController cc;
    public float speed = 1f;
    float gravity = 9.81f;
    float yspeed = 0;
    public float jumpForce = 2f;
    public float rotationSpeed = 1f;
    public float mass = 0.5f;
    Vector3 startPosition = new Vector3(-0.0410000011f, 4.57000017f, 0.023f);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        movement.Enable();
        jumpAction.Enable();
        cc = GetComponent<CharacterController>();

    }

    // Update is called once per frame
    void Update()
    {
        Vector2 moveVector = movement.ReadValue<Vector2>();
        yspeed -= gravity*Time.deltaTime*mass;
        if (cc.isGrounded) yspeed = 0;

        if (jumpAction.IsPressed()&&cc.isGrounded)
        {
            yspeed = jumpForce;
        }

        //Vector3 speedVector = new Vector3(0,yspeed, moveVector.y)*speed*Time.deltaTime
        Vector3 speedVector = transform.forward * moveVector.y * speed * Time.deltaTime;
        speedVector += Vector3.up * yspeed;
        //cc.SimpleMove(speedVector);
        Vector3 rotacija = Vector3.up*moveVector.x*Time.deltaTime*rotationSpeed;
        transform.Rotate(rotacija);
        cc.Move(speedVector);
        if (transform.position.y < -50)
        {
            transform.position=startPosition;
            yspeed = 0;
        }
    }
}
