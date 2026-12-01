using UnityEngine;

public class Rotation : MonoBehaviour
{
    public float sensetivity;

   
    float yRotation;
    float xRotation;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;  
    }

    // Update is called once per frame
    void Update()
    {
        //get mouse input
        float mouseX = Input.GetAxisRaw("Mouse X") * sensetivity;
        float mouseY = Input.GetAxisRaw("Mouse Y") * sensetivity;

        // Calculate rotation
        yRotation += mouseX;

        
        xRotation -= mouseY;
     
        //apply rotation to the player
        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0f);
      
    }
}
