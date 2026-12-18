using UnityEngine;
using UnityEngine.EventSystems;

public class playerMovement : MonoBehaviour
{
    [Header("Movement Variables")]
    public float moveSpeed;
        
    private Rigidbody rb;

    private Vector3 moveForce;

    [Header("Rotation Variables")]
    public float sensetivity;

    float yRotation;
    float xRotation;
    

    void Start()
    {
        rb = GetComponent<Rigidbody>();

    }

    void FixedUpdate()
    {
        //movement
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        moveForce = new Vector3(moveX, 0, moveZ) * moveSpeed;
        moveForce += transform.position;

        rb.MovePosition(moveForce);

        //rotation
        //get mouse input
        float mouseX = Input.GetAxis("Mouse X") * sensetivity;
        float mouseY = Input.GetAxis("Mouse Y") * sensetivity;

        // Calculate rotation
        yRotation += mouseX;

        xRotation += Mathf.Clamp(mouseY, -90f, 90f);

        //apply rotation to the player

        transform.rotation = Quaternion.Euler(0f, yRotation, 0f);
        


    }
}
