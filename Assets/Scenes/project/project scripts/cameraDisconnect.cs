using System.Collections;
using UnityEngine;

public class cameraDisconnect : MonoBehaviour
{
    GameObject cam;
     private GameObject messageBox;
    public bool textbox;
    Vector3 offset;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = GameObject.Find("Main Camera");
        messageBox.SetActive(false);

    }

    // Update is called once per frame
    void Update()
    {
        

    }
    private void FixedUpdate()
    {
       if (textbox == true)
        {
            messageBox.SetActive(true);
            StartCoroutine(StopCamera());
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            // StartCoroutine(StopCamera());
            textbox = true;
        }
    }

    IEnumerator StopCamera()
    {
        
        
            //offset = cam.transform.localPosition;
        cam.transform.parent = null;
        yield return null;
    }


}


