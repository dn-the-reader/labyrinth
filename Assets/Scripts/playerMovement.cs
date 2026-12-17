using UnityEngine;
using UnityEngine.EventSystems;

public class playerMovement : MonoBehaviour
{
    [Header("Movement Variables")]
    public float moveSpeed;
        
    private Rigidbody rb;

    private Vector3 moveForce;


    void Start()
    {
        rb = GetComponent<Rigidbody>();

    }

    void FixedUpdate()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        moveForce = new Vector3(moveX, 0, moveZ) * moveSpeed;
        moveForce += transform.position;

        rb.MovePosition(moveForce);
        rb.rotation = Quaternion.LookRotation(moveForce);
        
    }
}
