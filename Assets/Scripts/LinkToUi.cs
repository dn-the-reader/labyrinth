using UnityEngine;

public class LinkToUi : MonoBehaviour
{
    //just linking to background ui then starting the fade to black
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player")) { 
            Fade blackScreen = FindAnyObjectByType<Fade>();

            blackScreen.fadeOut();
        }
    }
}
