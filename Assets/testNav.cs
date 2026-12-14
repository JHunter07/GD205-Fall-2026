using UnityEngine;
using UnityEngine.AI;

public class testNav : MonoBehaviour

{
    [SerializeField] Transform destination;
    NavMeshAgent navAgent;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        navAgent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        navAgent.SetDestination(destination.position);
    }
}
