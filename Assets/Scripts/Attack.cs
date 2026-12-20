using UnityEngine;

public class Attack : MonoBehaviour
{

    public float damage;
    public float delay;

    Health otherHealth;

    void OnCollisionExit(Collision other)
    {
        otherHealth = other.gameObject.GetComponent<Health>();
        if (otherHealth != null) {
            otherHealth.takes_Damage(damage);
        }
    }

}
