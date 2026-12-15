
using UnityEngine;
using UnityEngine.SceneManagement;

public class FimDeFase : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            int proximaFase = SceneManager.GetActiveScene().buildIndex + 1;

            if (proximaFase < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(proximaFase);
            }
            else
            {
                Debug.Log("Parabéns! Você concluiu o jogo!");
            }
        }
    }
}