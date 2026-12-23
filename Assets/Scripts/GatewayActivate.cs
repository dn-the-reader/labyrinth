using UnityEngine;

public class GatewayActivate : MonoBehaviour
{
    [SerializeField] private GameObject[] gateways;
    public void activate(int openGate)
    {
        // - 1 becasue arrays start at 0
        gateways[openGate - 1].SetActive(true);

    }
}
