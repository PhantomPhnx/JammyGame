using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class TestScript : MonoBehaviour
{
    public GameObject cube;


    public float groundDistance;
    public Rigidbody rb;
    public float jumpForce = 10f;

    bool isGrounded;

    public Transform groundCheck;
    public LayerMask groundMask;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
    }

    void OnShoot(InputValue value)
    {
        if(value.isPressed)
        {
            Instantiate(cube, transform.position + Vector3.forward * 2, Quaternion.identity);
        }
    }

    void OnJump(InputValue value)
    {
        if(value.isPressed)
        {
            if (isGrounded)
            {
                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            }
        }
    }
    
}
