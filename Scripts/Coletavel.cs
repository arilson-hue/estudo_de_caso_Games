
using UnityEngine;

public class Coletavel : MonoBehaviour
{
    [Header("Som da coleta")]
    public AudioClip somColeta;
    [Range(0f, 1f)]
    public float volumeSom = 1f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GerenciadorMoedas.instancia.AdicionarMoeda();

            if (somColeta != null)
            {
                AudioSource.PlayClipAtPoint(
                    somColeta,
                    Camera.main != null
                        ? Camera.main.transform.position
                        : transform.position,
                    volumeSom
                );
            }

            Destroy(gameObject);
        }
    }
}
