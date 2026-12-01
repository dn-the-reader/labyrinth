using UnityEngine;
using UnityEngine.EventSystems;

public class playerMovement : MonoBehaviour
{
    [Header("Movement Variables")] 
    public float moveSpeed = 1f;
    
        
    private Rigidbody rb;

    private Vector3 moveForce;
    private Vector3 moveDirection;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        moveForce = transform.forward * moveY + transform.right * moveX;

        rb.AddForce(moveForce.normalized * moveSpeed, ForceMode.Force);

        
    }
}
