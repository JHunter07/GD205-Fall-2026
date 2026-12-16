
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Timeline;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class Enemyscript : MonoBehaviour
{
    public Transform dest;
    private NavMeshAgent enemy;
    public GameObject player;
    public float health = 100;
    public bool canAttack;
    GameInput input = new GameInput();
   // public InputActionAsset inputActions;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemy = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        if (enemy == null) return;
        // float destVal = 5.0f;
        //  float dest = Vector3.Distance(enemy.transform.position, player.position);
        if (dest != null)
        {
            enemy.isStopped = false;
            enemy.SetDestination(dest.position);   // move to dest

        }
        else
        {
            // enemy.SetDestination(enemy.transform.position); // idk stop moving or something
            enemy.isStopped = true;
        }


    }

    public void DamageTaken(float damage = 10f)
    {
        health -= damage;
    }
    /*   private void OnTriggerEnter(Collider col)
       {
           if (col.transform.CompareTag("Player")) {

               dest = col.transform; // move towards the player
               canAttack = true; // enemy in nearby for attack
               newPlayer playerScript = col.GetComponent<newPlayer>();
               if (playerScript != null)
               {
                   playerScript.Enemy = gameObject; 
                   playerScript.canAttack = true;// player attack is allowed to activate
               }


           }*/
    private void OnTriggerEnter(Collider col)
    {
        
        if (col.CompareTag("Player"))
        {
            dest = col.transform;
            canAttack = true;
           /* //gameObject.GetComponent<newPlayer>().enabled = false; // trying to disable controls so player cant move
            //Cursor.visible=true; // have the cursor on so it can select between the 2 buttons 
            //Cursor.lockState = CursorLockMode.None; */

            newPlayer playerScript = col.GetComponent<newPlayer>();
            
            if (playerScript != null)
            {
                playerScript.Enemy = gameObject;
                playerScript.canAttack = true;
            }
           // input.FindAction("newPlayer").Disable();
        }
}
private void OnTriggerExit(Collider col)
    {
        if (col.transform.CompareTag("Player"))
        {

            dest = null;
            canAttack = false;
            newPlayer playerScript = col.GetComponent<newPlayer>();
            if (playerScript != null)
            {
                playerScript.Enemy = null;
                playerScript.canAttack = false;
            }
        }
    }



}
