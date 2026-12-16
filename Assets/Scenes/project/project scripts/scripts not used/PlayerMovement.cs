using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private float speed = 5f;
    [SerializeField] private float gravity = -10f;
    [SerializeField] private float jumpforce = 4f;
    private CharacterController characterController;
    float yvelocity;
    void Start()
    {
        characterController = GetComponent<CharacterController>();
    }
     void Update()
    {
        float horizantal = Input.GetAxis("Horizantal");
        float vertical = Input.GetAxis("Vertical");
        Vector3 movement = (transform.right * horizantal + transform.forward * vertical).normalized;
        movement *= speed;
        if (characterController.isGrounded&&yvelocity < 0)
        {
            yvelocity= - 2;
        }
        if (Input.GetKeyDown(KeyCode.Space)&& characterController.isGrounded)
        {
            yvelocity = jumpforce; 
        }
        yvelocity += gravity * Time.deltaTime;// makes the player fall naturally
        movement.y = yvelocity;
        characterController.Move(movement * Time.deltaTime);
    }
}
