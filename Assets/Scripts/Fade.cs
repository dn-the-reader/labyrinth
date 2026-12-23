using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Fade : MonoBehaviour
{
    Image background;
    [SerializeField] int LoopsForfade;

    void Start()
    {
        background = GetComponent<Image>();
        SetAlpha(0F);
        
    }

    public void fadeOut()
    {
        //starting fade coroutine
        StartCoroutine(FadeRoutine());

        //stops all enemies 
        foreach (enemy_ai enemy in FindObjectsByType<enemy_ai>())
        {
            Destroy(enemy.gameObject);
        }
    }

    //IEnumerator to delay for one frame every loop
    IEnumerator FadeRoutine()
    {
        float alpha = 0;

        for (int i = 0; i <= LoopsForfade; i++)
        {
            if (i > 0)
            {
                alpha = (float)i / LoopsForfade;
                SetAlpha(alpha);
                yield return null;
            }
            else
            {
                yield return null;
            }
        } 

        yield return new WaitForSeconds(2f);
        gameOver();

    }

    void SetAlpha(float alpha)
    {
        Color colour = background.color;
        colour.a = alpha;
        background.color = colour;
    }

    void gameOver()
    {
        Application.Quit();
    }

}
