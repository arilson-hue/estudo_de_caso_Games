
using UnityEngine;

public class SpawnInicial : MonoBehaviour
{
    public Transform personagem;
    public Transform pontoSpawn;

    void Awake()
    {
        Checkpoint.ResetarCheckpoint();

        if (personagem == null || pontoSpawn == null)
        {
            Debug.LogError("SpawnInicial: personagem ou pontoSpawn não configurado!");
            return;
        }

        personagem.position = pontoSpawn.position;

        Rigidbody2D rb = personagem.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.position = pontoSpawn.position;
            rb.linearVelocity = Vector2.zero;
        }

        Physics2D.SyncTransforms();
    }
}
