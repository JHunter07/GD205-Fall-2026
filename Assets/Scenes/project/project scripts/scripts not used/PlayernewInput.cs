using UnityEngine;
using UnityEngine.InputSystem;

public class PlayernewInput : MonoBehaviour
{
    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Jump(InputAction.CallbackContext context) {

        rb.AddForce(new Vector3(0, 100, 0));
    }
   
    public void Movement(InputAction.CallbackContext context)
    {

    }
}
