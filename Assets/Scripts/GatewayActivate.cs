using UnityEngine;

public class GatewayActivate : MonoBehaviour
{
    public GameObject gateway1;
    public GameObject gateway2;
    public GameObject gateway3;
    public GameObject gateway4;

    public void activate(int openGate)
    {
        switch (openGate)
        {
            case 1: gateway1.SetActive(true);
                break;

            case 2: gateway2.SetActive(true); 
                break;

            case 3: gateway3.SetActive(true); 
                break;

            case 4: gateway4.SetActive(true); 
                break;

            default: break;

        }
    }
}
