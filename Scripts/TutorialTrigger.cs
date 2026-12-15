
using UnityEngine;

public class TutorialTrigger : MonoBehaviour
{
    public GameObject textoTutorial;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            textoTutorial.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            textoTutorial.SetActive(false);
        }
    }
}