using UnityEngine;
using UnityEngine.InputSystem;

public class Player205 : MonoBehaviour
{
    InputAction moveAction;
    public bool Attack;

    public GameObject Enemynearby;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Space) && Attack)
        {
            // Upon attacking, destroy nearbyEnemy if there is currently a reference to it 
            if (Enemynearby != null) { }
           // {
                // if (nearbyEnemy.GetComponent<Boss>().health > 0)
                //  {

            //    //      nearbyEnemy.GetComponent<Boss>().TakeDamage(10);
            //}
            //else
            //{
            //    Destroy(nearbyEnemy);
           }



            Debug.Log(moveAction.ReadValue<Vector2>());
        GetComponent<Animator>().SetFloat("walk", moveAction.ReadValue<Vector2>().y);
    }

    void OnTriggerEnter(Collider col)
    {
        if (col.CompareTag("Enemy"))
        {
            Attack = true;
            Enemynearby = col.gameObject;

        }

        void OnTriggerExit(Collider2D col)
        {
            if (col.CompareTag("Enemy"))
            {
                Attack = false; // Prevent attack
                Enemynearby = null; // Removes enemy from nearbyEnemy reference when enemy exits collider
            }

        }
    }
    }
