using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.AI; // added specific directives to grant aceess to specific classes 


public class BasicNav : MonoBehaviour
{
    public Transform destination;// create a destination that allows the character to go to
    NavMeshAgent basicAgent;// tells where the character can go 
    LayerMask Beam;
    private void Awake()
    {
        Beam = LayerMask.GetMask("wall","Character");
      
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        basicAgent.SetDestination(destination.position);
    }

    private void FixedUpdate()
    {
        // Hit;
        //if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out Hit,
        //    Mathf.Infinity,Beam){

            //.DrawRay(transform.position, transform.TransformDirection(Vector3.forward)


               // hit.distance, Color.yellow);
        
        //}
    }
}
