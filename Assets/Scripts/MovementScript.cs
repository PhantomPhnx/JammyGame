using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class MovementScript : MonoBehaviour
{
    public float sprintSpeed;
    public float walkSpeed;
    public float jumpHight;
    public float gravity;
    public float groundDistance;
    public float jumpSpeed;
    public float _speed;
    public int JumpCharges;

    public Transform groundCheck;
    public LayerMask groundMask;
    public CharacterController cont;
    public Vector3 move { get; private set;}

    private Vector2 xz;
    private bool isGrounded;
    private Vector3 velocity;
    private Vector3 acceleration;
    private int jumpCharges;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _speed = walkSpeed;
    }

    void OnMove(InputValue value)
    {
        xz = value.Get<Vector2>();
    }

    // Update is called once per frame

    void Update()
    {
        move = transform.right * xz.x + transform.forward * xz.y;

        

        Mathf.Clamp(xz.x, -1, 1);
        Mathf.Clamp(xz.y, -1, 1);


        
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
            jumpCharges = JumpCharges;
        }
    
        

        if (!isGrounded)
        {
            acceleration = Vector3.Lerp(acceleration, new Vector3(0,0,0), Time.deltaTime * 2);
            cont.Move((move) * jumpSpeed * Time.deltaTime);
        }
        else
        {
            cont.Move(move * _speed * Time.deltaTime);
        }

        velocity.y += gravity * Time.deltaTime;

        cont.Move(velocity * Time.deltaTime);
        
    }

    void OnJump(InputValue value)
    {
        if (value.isPressed && (isGrounded || jumpCharges>0))
        {
            velocity.y = Mathf.Sqrt(jumpHight * -2 * gravity);
            acceleration = move;
            jumpSpeed = _speed;
            jumpCharges--;
        }
    }

    void OnSprint(InputValue value)
    {
        if (value.isPressed && (xz.x!=0 || xz.y!=0) && isGrounded)
        {
            _speed = sprintSpeed;
        }
        if (!value.isPressed)
        {
            _speed = walkSpeed;
        }
    }

    void OnSpawn(InputValue value)
    {
        if (value.isPressed)
        {
            spawnManager.instance.SpawnWave();
        }
    }

}
