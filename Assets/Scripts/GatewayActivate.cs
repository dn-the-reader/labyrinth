using UnityEngine;

public class GatewayActivate : MonoBehaviour
{
    [SerializeField] private GameObject[] gateways;
    public void activate(int openGate)
    {

        gateways[openGate - 1].SetActive(true);

    }
}
