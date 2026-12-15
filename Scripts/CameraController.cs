
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform jogador;
    public float suavidade = 0.15f;

    private float velocidadeX;
    private float velocidadeY;

    void LateUpdate()
    {
        if (jogador == null)
            return;

        float novaPosicaoX = Mathf.SmoothDamp(
            transform.position.x,
            jogador.position.x,
            ref velocidadeX,
            suavidade
        );

        float alvoY = Mathf.Max(
            transform.position.y,
            jogador.position.y
        );

        float novaPosicaoY = Mathf.SmoothDamp(
            transform.position.y,
            alvoY,
            ref velocidadeY,
            suavidade
        );

        transform.position = new Vector3(
            novaPosicaoX,
            novaPosicaoY,
            transform.position.z
        );
    }

    public void ReposicionarNoJogador()
    {
        if (jogador == null)
            return;

        transform.position = new Vector3(
            jogador.position.x,
            jogador.position.y,
            transform.position.z
        );

        velocidadeX = 0;
        velocidadeY = 0;
    }
}
