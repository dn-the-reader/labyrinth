using System.Transactions;
using UnityEngine;

public class GateTeleport : MonoBehaviour
{
    public int gateNum;
    Transform colided;
    Vector3 newPos;

    void OnCollisionEnter(Collision other)
    {
        if (enabled)
        {
            colided = other.gameObject.GetComponent<Transform>();
            newPos = transform.position;

            switch (gateNum)
            {
                case 1:
                    newPos.x -= 10;
                    colided.position = newPos;
                    break;

                case 2:
                    newPos.z += 10;
                    colided.position = newPos;
                    break;

                case 3:
                    newPos.x += 10;
                    colided.position = newPos;
                    break;

                case 4:
                    newPos.z -= 10;
                    colided.position = newPos;
                    break;

                default: break;
            }
        }
    }
}
