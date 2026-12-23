using System.Transactions;
using Unity.VisualScripting;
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
            //teleporting player specific directions depending on gate num
            colided = other.gameObject.GetComponent<Transform>();
            newPos = transform.position;
            newPos.y = colided.position.y;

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
