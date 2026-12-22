using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float acceleration = 50f;
    [SerializeField] private Transform orientation;

    private Rigidbody rb;
    private Vector2 input;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        orientation = GetComponentInChildren<Transform>();
    }

    void Update()
    {
        input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        input = Vector2.ClampMagnitude(input, 1f);
    }

    void FixedUpdate()
    {
        //passes orientation forward direction and makes a vector referencing the y plane, basically a line on the ground pointing forward

        Vector3 forward = Vector3.ProjectOnPlane(orientation.forward, Vector3.up).normalized;

        //gets the right/left vector
        Vector3 right = Vector3.Cross(Vector3.up, forward);

        //makes target 
        Vector3 target = (right * input.x + forward * input.y) * moveSpeed;

        Vector3 current = rb.linearVelocity;

        current.y = 0f;

        Vector3 change = Vector3.MoveTowards(current, target, acceleration * Time.fixedDeltaTime) - current;

        rb.AddForce(change, ForceMode.VelocityChange);
    }
}
