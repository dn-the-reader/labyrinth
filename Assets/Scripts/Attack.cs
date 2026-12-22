using UnityEngine;

public class Attack : MonoBehaviour
{

    public float damage;

    Health otherHealth;

    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            otherHealth = other.gameObject.GetComponent<Health>();

            if (otherHealth != null)
            {
                otherHealth.takes_Damage(damage);
            }
        }
    }
}
