using UnityEngine;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviour
{
    //setting health and invulnerability frames
    public float maxHealth;
    public float healthRemaining;

    public int invunFrames;
    public int invunTime;

    AudioSource grunt;
    void Start()
    {
        //initilising health
        healthRemaining = maxHealth;

        grunt = GetComponent<AudioSource>();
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
        if (invunTime <= 0)
        {
            healthRemaining -= damage;
            invunTime = invunFrames;

            //playing grunt sfx
            grunt.Play();

            if (healthRemaining <= 0)
            {
                if (CompareTag("Player"))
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
