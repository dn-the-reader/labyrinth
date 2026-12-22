using UnityEngine;

public class Rotation : MonoBehaviour
{
    public float sensetivity;
   
    float yRotation;
    float xRotation;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;  
    }

    void Update()
    {
        //get mouse input
        float mouseX = Input.GetAxis("Mouse X") * sensetivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensetivity * Time.deltaTime;

        // Calculate rotation
        yRotation += mouseX;

        xRotation += Mathf.Clamp(mouseY, -45f, 45f);

        //apply rotation to the player

       transform.rotation = Quaternion.Euler(-xRotation, yRotation, 0f);
        
        
        //transform.Rotate(rotating);
       
    }
}
