
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LinhaDaMorte : MonoBehaviour
{
    [Header("Configuração")]
    public Transform jogador;
    public float distanciaDoJogador = 2f;
    public float tempoParaReiniciar = 1f;

    [Header("Som da morte")]
    public AudioClip somMorte;
    [Range(0f, 1f)]
    public float volumeMorte = 1f;

    private float alturaMaxima;
    private bool jogadorMorreu;

    void Start()
    {
        if (jogador == null)
        {
            GameObject objetoJogador =
                GameObject.FindGameObjectWithTag("Player");

            if (objetoJogador != null)
                jogador = objetoJogador.transform;
        }

        if (jogador == null)
        {
            Debug.LogError("LinhaDaMorte: jogador não encontrado!");
            enabled = false;
            return;
        }

        alturaMaxima = jogador.position.y;
        AtualizarPosicao();
    }

    void Update()
    {
        if (jogadorMorreu || jogador == null)
            return;

        if (jogador.position.y > alturaMaxima)
            alturaMaxima = jogador.position.y;

        AtualizarPosicao();
    }

    void AtualizarPosicao()
    {
        Vector3 posicao = transform.position;
        posicao.y = alturaMaxima - distanciaDoJogador;
        transform.position = posicao;
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (jogadorMorreu || !outro.CompareTag("Player"))
            return;

        jogadorMorreu = true;

        TocarSomMorte();

        StartCoroutine(ReiniciarFase());
    }

    void TocarSomMorte()
    {
        if (somMorte == null)
            return;

        GameObject objetoSom = new GameObject("SomDaMorte");

        DontDestroyOnLoad(objetoSom);

        AudioSource audio = objetoSom.AddComponent<AudioSource>();

        audio.clip = somMorte;
        audio.volume = volumeMorte;
        audio.spatialBlend = 0f;
        audio.Play();

        Destroy(objetoSom, somMorte.length);
    }

    IEnumerator ReiniciarFase()
    {
        yield return new WaitForSeconds(tempoParaReiniciar);

        if (Checkpoint.TemCheckpoint)
        {
            Rigidbody2D rb = jogador.GetComponent<Rigidbody2D>();

            jogador.position = Checkpoint.PosicaoSalva;

            if (rb != null)
            {
                rb.position = Checkpoint.PosicaoSalva;
                rb.linearVelocity = Vector2.zero;
                rb.gravityScale = 3;
                rb.simulated = true;
            }

            Physics2D.SyncTransforms();
            alturaMaxima = jogador.position.y;
            AtualizarPosicao();

            CameraController cameraController =
                FindFirstObjectByType<CameraController>();

            if (cameraController != null)
                cameraController.ReposicionarNoJogador();

            jogadorMorreu = false;
        }
        else
        {
            SceneManager.LoadScene(
                SceneManager.GetActiveScene().buildIndex
            );
        }
    }
}
