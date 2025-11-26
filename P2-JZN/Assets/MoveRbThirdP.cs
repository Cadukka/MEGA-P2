using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveRbThirdP : MonoBehaviour
{
    [Header("Movimento")]
    private float moveSpeed_;
    public float walkSpeed_;
    public float sprintSpeed_;
    public float groundDrag;

    [Header("checa chao")]
    public LayerMask whatisground;
    public bool grounded;
    public float Playerheight = 1;
   
    [Header("pulo")]
    public float jumpForce_;
    public float jumpCooldown_;
    public float airMultiplier_;
    bool readyToJump_;

    [Header("agachar")]
    public float crouchSpeed_;
    public float crouchYScale_;
    private float startYScale_;

    [Header("Keybind")]
    public KeyCode jumpKey_ = KeyCode.Space;
    public KeyCode SprintKey_ = KeyCode.LeftShift;
    public KeyCode crouchtKey_= KeyCode.LeftControl;

    public Transform orientation;
    
    float horizontalInput;
    float verticalInput;
    Vector3 moveDirection;
    Rigidbody rb;
    public MovementState state;
    public enum MovementState
    {
        walking,       
        sprinting,
        air,
        crouching,
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        readyToJump_ = true;
        startYScale_ = transform.localScale.y;
    }
    private void Update()
    {
        grounded = Physics.Raycast(transform.position, Vector3.down, Playerheight * 0.5f + 0.2f, whatisground);
        //metodos
        MyInputs();
        ControleDeVelocidade();
        StateHandler();

        if (grounded) 
        {
         rb.linearDamping = groundDrag;
        Debug.Log("chaooo");
        }
           
        else
        {
            rb.linearDamping = 0;
        }
            
    }

    void FixedUpdate()
    {
        MovePlayer();
    }

    private void MyInputs()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");
        //pular
        if (Input.GetKey(jumpKey_) && readyToJump_ && grounded)
        {
            readyToJump_ = false;
            Pulim();
            Invoke(nameof(ResetPulo), jumpCooldown_);
        }
        //agachar
        if (Input.GetKey(crouchtKey_))
        {
            transform.localScale = new Vector3(transform.localScale.x,crouchYScale_,transform.localScale.z);
            rb.AddForce(Vector3.down*5f,ForceMode.Impulse);
        }
        //pararagachamento
        if (Input.GetKeyUp(crouchtKey_))
        {
            transform.localScale = new Vector3(transform.localScale.x, startYScale_, transform.localScale.z);
        }
    }
    private void StateHandler()
    {
        //sprint
        if (grounded && Input.GetKey(SprintKey_))
        {
            state = MovementState.sprinting;
            moveSpeed_ = sprintSpeed_;
        }
       
        //walk
        else if (grounded)
        {
            state = MovementState.walking; 
            moveSpeed_ = walkSpeed_;
        }
        //air
        else
        {
            state=MovementState.air;

        }
        //crouching
        if (Input.GetKey(crouchtKey_))
        {
            state = MovementState.crouching;
            moveSpeed_=crouchSpeed_;
        }
    }
    private void MovePlayer()
    {
        moveDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;
        //noch�o
        if (grounded)
            rb.AddForce(moveDirection.normalized * moveSpeed_ * 10f, ForceMode.Force);
        //pulando
        else if (!grounded)
            rb.AddForce(moveDirection.normalized * moveSpeed_ * 10f * airMultiplier_, ForceMode.Force);

    }
    private void ControleDeVelocidade()
    {
        Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        if (flatVel.magnitude > moveSpeed_)
        {
            Vector3 limitedVel = flatVel.normalized * moveSpeed_;
            rb.linearVelocity = new Vector3(limitedVel.x, rb.linearVelocity.y, limitedVel.z);
        }
    }
    private void Pulim()
    {
        //reseta velocidade de pulo
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        rb.AddForce(transform.up * jumpForce_, ForceMode.Impulse);
    }
    void ResetPulo()
    {
        readyToJump_ = true;

    }
    void OnDrawGizmos()
    {
        Gizmos.color= Color.red;
        Gizmos.DrawRay(transform.position, Vector3.down * (Playerheight * 0.5f + 0.2f));

    }
}
