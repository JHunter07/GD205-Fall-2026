using UnityEngine;

public class new205player : MonoBehaviour
{

    
        public Transform dialogueUI;
        public Transform harryDialogueUI;


        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }

        void OnTriggerEnter(Collider trig)
        {
            if (trig.name == "player")
            {
                harryDialogueUI.gameObject.SetActive(true);
            }

        }

        void OnTriggerExit(Collider trig)
        {
            if (trig.name == "player")
            {
                harryDialogueUI.gameObject.SetActive(false);
            }

        }
    
}
