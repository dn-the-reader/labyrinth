using UnityEngine;
using UnityEngine.EventSystems;

public class playerMovement : MonoBehaviour
{
    [Header("Movement Variables")]
    public float moveSpeed;
        
    private Rigidbody rb;

    private Vector3 moveForce;

    public Transform rotation;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rotation = GetComponentInChildren<Transform>(rotation);
    }

    void FixedUpdate()
    {
        //movement
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
       

        moveForce = moveX * rotation.forward + moveZ * rotation.right;

        //moveForce += transform.position;

        rb.AddForce(moveForce * moveSpeed, ForceMode.Force);

    }
}
