using UnityEngine;
using UnityEngine.InputSystem;


public class playerMove : MonoBehaviour

{
    [SerializeField] 
    public
float moveSpeed = 5f; // speed of the player movement
    [SerializeField]
    private Transform cameraTransform;
    private Rigidbody rb; 

    InputAction moveAction; //create a new InputAction object called moveAction
    InputAction lookAction; //create a new InputAction object called lookAction
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("move");
        lookAction = InputSystem.actions.FindAction("look");
    }

    void FixedUpdate()
    {
        Vector2 rawMove = moveAction.ReadValue<Vector2>();
        //  Debug.Log("Raw move input= " + rawMove);
        Vector3 directionMove = new Vector3(rawMove.x, 0f, rawMove.y);
        GetComponent<Rigidbody>().AddRelativeForce(directionMove);
        Vector2 rawLook = lookAction.ReadValue<Vector2>();
      //  Debug.Log("Raw move input= " + rawLook);// to show it in console
       // Vector3 look = new Vector3(rawLook.y, rawLook.x, 0f);
       // transform.Rotate(look);
    }

    void Update()
    {
      
        Vector2 rawMove = moveAction.ReadValue<Vector2>();
        Vector2 rawLook = lookAction.ReadValue<Vector2>();

        if (moveAction.WasPressedThisFrame())
        { 
            transform.position += new Vector3(rawMove.x, 0f, rawMove.y);
        }
        //   if (transform.position == enemy.position) {
        //     Debug.Log("dkjfhdkejhfehfdjk");
        //     transform.position = new Vector3(18, 1, 7);
        //Destroy(enemy.gameObject);
        //    enemy.position = new Vector3(500, 500, 500);
        // }
        // for (int i = 0; i < 15; i++)
        //{

        //  if (transform.position + new Vector3(0f, -1, 0) == BlueBoard.position)
        //  {
        //      Debug.Log("instanttransmission");
        //     transform.position = BlueBoard.position + new Vector3(0f, 1f, 0f);
        //  }
        // }

    }
    
}