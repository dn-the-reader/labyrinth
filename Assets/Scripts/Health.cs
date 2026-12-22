using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviour
{
    //setting health and invulnerability frames
    public float maxHealth;
    public float healthRemaining;

    public int invunFrames;
    public int invunTime;

    void Start()
    {
        //initilising health
        healthRemaining = maxHealth;
    }

 
    void FixedUpdate()
    {
        //lowering invun
        if (invunTime > 0)
        {
            invunTime -= 1;
        }

    }

    public void takes_Damage(float damage)
    {
        if (invunFrames == 0)
        {
            healthRemaining -= damage;
            invunTime = invunFrames;

            if (healthRemaining <= 0)
            {
                if (tag == "Player")
                {
                    //restart scene
                    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                }
                else
                {
                    Destroy(gameObject);
                }

            }
        }
    }
}
