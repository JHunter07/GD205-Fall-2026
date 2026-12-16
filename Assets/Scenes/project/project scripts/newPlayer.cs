using Unity.Collections.Tests.CoreCLR.TestJobs;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal.Internal;
using UnityEngine.SceneManagement;

public class newPlayer : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 10f; 
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private float Gravity = 20.0f;
    [SerializeField] private float LookSensitivity = 0.2f;
    [SerializeField] private float LookAngleLimit = 90f;
    private Camera mainCamera;
    private CharacterController characterController;
    private InputAction moveInput;
    private InputAction jumpInput;
    private bool hasjumped;
    private float currentMoveSpeed = 0.0f;
    private Vector3 moveDirection = Vector3.zero;
    private float lookAngle = 0.0f;
    public GameObject Enemy;
    public bool canAttack; // allows player to attack nearby enemies 

    Vector3 offset;
    private Rigidbody rb;
    //private Vector2 moveInput;
    //private float speed = 3f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        mainCamera = GetComponentInChildren<Camera>();
        characterController = GetComponent<CharacterController>();
        moveInput = InputSystem.actions.FindAction("Move");
        jumpInput = InputSystem.actions.FindAction("Jump");
        jumpInput.started += Jumped;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        currentMoveSpeed = moveSpeed;
    }
    private void Update()
    {
        Vector2 moveVector = moveInput.ReadValue<Vector2>();
        Vector2 mouseDelta = new Vector2(Mouse.current.delta.x.ReadValue(), Mouse.current.delta.y.ReadValue());

        if (!characterController.isGrounded)
            hasjumped = false;

        HandleMovement(moveVector);
        HandleLooking(mouseDelta);

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
            if (keyboard.eKey.wasPressedThisFrame && canAttack)
            {
                Enemyscript enemyScript = Enemy.GetComponent<Enemyscript>();

                // Upon attacking, destroy nearbyEnemy if there is currently a reference to it 
                if (Enemy != null)
                {
                    enemyScript.DamageTaken(10);
                    if (Enemy.GetComponent<Enemyscript>().health > 0)
                    {
                        Enemy.GetComponent<Enemyscript>().DamageTaken(10);
                    }
                    else
                    {
                        Destroy(Enemy);
                    }

                }



                if (keyboard.tKey.wasPressedThisFrame)
                {
                    ResetTheGame();
                }
            }
      /*  if (keyboard != null)
        {
            if (keyboard.Input.GetButtonDown("Sarcasm") && canAttack)
            {
                Enemyscript enemyScript = Enemy.GetComponent<Enemyscript>();

                // Upon attacking, destroy nearbyEnemy if there is currently a reference to it 
                if (Enemy != null)
                {
                    enemyScript.DamageTaken(10);
                    if (Enemy.GetComponent<Enemyscript>().health > 0)
                    {
                        Enemy.GetComponent<Enemyscript>().DamageTaken(10);
                    }
                    else
                    {
                        Destroy(Enemy);
                    }

                }
            }
        }*/



        if (keyboard.zKey.wasPressedThisFrame)
        {
            offset = mainCamera.transform.localPosition;
            mainCamera.transform.parent = null;
        }

        if (keyboard.zKey.wasReleasedThisFrame)
        {
            mainCamera.transform.parent = transform;
            mainCamera.transform.localPosition = offset;
        }
    }

    private void HandleMovement(Vector2 moveVector){
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);

        float oldY = moveDirection.y;
        Vector2 newSpeed = new Vector2(moveVector.y * currentMoveSpeed, moveVector.x * currentMoveSpeed);

        moveDirection = (forward * newSpeed.x) + (right * newSpeed.y);
        //moveDirection.y = oldY;
        if (hasjumped && characterController.isGrounded)
            moveDirection.y = jumpForce;
        else
            moveDirection.y = oldY;

        if (!characterController.isGrounded)
            moveDirection.y -= Gravity * Time.deltaTime;

        characterController.Move(moveDirection * Time.deltaTime);
        
    }
  //  public void Jump(InputAction.CallbackContext context)
    //{
//if (context.performed)
      //  {
            // rb.AddForce(new Vector3(0, 100, 0));

      //      rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

      //  }
  //  }

    public void Movement(InputAction.CallbackContext context)
    {
       // moveInput = context.ReadValue<Vector2>();
        
    }

    private void FixedUpdate()
    {
        //rb.linearVelocity = new Vector3(moveInput.x,rb.linearVelocity.y, moveInput.y);
        // movement *= speed;
       // Vector3 move = new Vector3(moveInput.x, 0f, moveInput.y) * moveSpeed;
//rb.linearVelocity = new Vector3(move.x, rb.linearVelocity.y, move.z);


    }
    private void Jumped(InputAction.CallbackContext _) {
        hasjumped = true;
    
    
    }
    private void HandleLooking(Vector2 mouseDelta) {
        lookAngle += -mouseDelta.y * LookSensitivity;
        lookAngle = Mathf.Clamp(lookAngle,-LookAngleLimit, LookAngleLimit);
        mainCamera.transform.localRotation = Quaternion.Euler(lookAngle, 0, 0);
        transform.rotation *= Quaternion.Euler(0, mouseDelta.x * LookSensitivity, 0);

    }

    private void ResetTheGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }


}


