using UnityEngine;
using UnityEngine.EventSystems;

public class playerMovement : MonoBehaviour
{
    [Header("Movement Variables")] 
    public float moveSpeed;
    
        
    private Rigidbody rb;

    private Vector3 moveForce;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");

        moveForce = new Vector3(moveX, 0, moveY) * moveSpeed;
        moveForce += transform.position;

        rb.MovePosition(moveForce);

        
    }
}
