using System.Collections;
using UnityEditor.VersionControl;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class DialogueBox : MonoBehaviour
{
  // public  GameInput input = new GameInput();
   // input.Enable();
   ///input.Disable();
        
    public GameObject messageBox;
    public GameObject Enemy;
    public InputActionAsset inputActions;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        messageBox.SetActive(false);   
    }

    // Update is called once per frame
   // void Update()
    //{
        
    //}
    private void OnTriggerEnter(Collider col)
    {
        if (col.CompareTag("Player"))
            {
           // inputActions.Disable();
            //  Cursor.lockState = CursorLockMode.None;
            //
            //input.FindAction("newPlayer").Disable();  
            StartCoroutine(Display());
        }
        else
        {
            //Cursor.lockState = CursorLockMode.Locked;
        }
    }

    IEnumerator Display() {
       
        //GameInput.DeactivateInput();
       // gameObject.GetComponent<newPlayer>().enabled = false; // trying to disable controls so player cant move
        Cursor.visible = true; // have the cursor on so it can select between the 2 buttons 
        Cursor.lockState = CursorLockMode.None;
        //input.FindAction("newPlayer").Disable();

        messageBox.SetActive(true);
        yield return new WaitForSeconds(3);
        if ( Enemy = null)
        {
            messageBox.SetActive(false); 
        }
       
      //  messageBox.SetActive(false);
    }
}
