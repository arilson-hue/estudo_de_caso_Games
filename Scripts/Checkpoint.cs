
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [Header("Configuração")]
    public Transform pontoRespawn;

    [Header("Som do checkpoint")]
    public AudioClip somCheckpoint;

    [Range(0f, 1f)]
    public float volumeSom = 1f;

    public static bool TemCheckpoint { get; private set; }
    public static Vector3 PosicaoSalva { get; private set; }

    private bool ativado;

    public static void ResetarCheckpoint()
    {
        TemCheckpoint = false;
        PosicaoSalva = Vector3.zero;
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (!outro.CompareTag("Player"))
            return;

        if (ativado)
            return;

        ativado = true;

        PosicaoSalva = pontoRespawn != null
            ? pontoRespawn.position
            : transform.position;

        TemCheckpoint = true;

        if (somCheckpoint != null)
        {
            Vector3 posicaoSom = Camera.main != null
                ? Camera.main.transform.position
                : transform.position;

            AudioSource.PlayClipAtPoint(
                somCheckpoint,
                posicaoSom,
                volumeSom
            );
        }

        Debug.Log("Checkpoint ativado!");
    }
}
