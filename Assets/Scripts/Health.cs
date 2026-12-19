using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviour
{

    public float maxHealth;
    float healthRemaining;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        healthRemaining = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {

    }

    void takes_Damage(int damage)
    {
        healthRemaining -= damage;

        if (healthRemaining <= 0)
        {
            if(tag == "Player")
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
            else
            {
              Destroy(gameObject);
            }
                
        }
    }
}
