
using UnityEngine;

public class MovimentoJogador : MonoBehaviour
{
    [Header("Movimentação")]
    public float velocidade = 3.5f;
    public float velocidadeCorrida = 7f;
    public float velocidadeEscalada = 3f;

    [Header("Pulo")]
    public float forcaPulo = 18f;
    public float forcaPuloEscalada = 12f;
    public float impulsoHorizontal = 8f;

    [Header("Corrida")]
    public float multiplicadorAnimacaoCorrida = 1.5f;

    [Header("Efeitos Sonoros")]
    public AudioClip somPulo;
    public AudioClip somEscalada;
    public AudioClip somAterrissagem;

    private AudioSource audioEfeitos;
    private AudioSource audioEscalada;

    private Rigidbody2D rb;
    private Collider2D colisor;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private bool estaEscalando;
    private bool tocandoParede;
    private bool estaCaindo;

    private bool estavaNoChao;
    private bool primeiraVerificacaoChao = true;

    private LayerMask camadaChao;
    private LayerMask camadaParede;

    private readonly RaycastHit2D[] resultadosChao = new RaycastHit2D[5];

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        colisor = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        camadaChao = LayerMask.GetMask("Default");
        camadaParede = LayerMask.GetMask("Parede");

        // AudioSource para efeitos sonoros.
        audioEfeitos = GetComponent<AudioSource>();

        if (audioEfeitos == null)
            audioEfeitos = gameObject.AddComponent<AudioSource>();

        audioEfeitos.playOnAwake = false;
        audioEfeitos.spatialBlend = 0;

        // AudioSource exclusivo para o som contínuo da escalada.
        audioEscalada = gameObject.AddComponent<AudioSource>();
        audioEscalada.clip = somEscalada;
        audioEscalada.loop = true;
        audioEscalada.playOnAwake = false;
        audioEscalada.spatialBlend = 0;
    }

    void Update()
    {
        float movimento = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        bool segurandoShift =
            Input.GetKey(KeyCode.LeftShift) ||
            Input.GetKey(KeyCode.RightShift);

        // Detecta o chão.
        Bounds limites = colisor.bounds;

        Vector2 origemChao = new Vector2(
            limites.center.x,
            limites.min.y + 0.02f
        );

        int quantidadeContatos = Physics2D.RaycastNonAlloc(
            origemChao,
            Vector2.down,
            resultadosChao,
            0.12f,
            camadaChao
        );

        bool estaNoChao = false;

        for (int i = 0; i < quantidadeContatos; i++)
        {
            if (resultadosChao[i].collider != null &&
                resultadosChao[i].collider != colisor &&
                resultadosChao[i].normal.y > 0.5f)
            {
                estaNoChao = true;
                break;
            }
        }

        // Detecta aterrissagem.
        if (primeiraVerificacaoChao)
        {
            estavaNoChao = estaNoChao;
            primeiraVerificacaoChao = false;
        }
        else
        {
            if (estaNoChao && !estavaNoChao && !estaEscalando)
            {
                if (somAterrissagem != null)
                    audioEfeitos.PlayOneShot(somAterrissagem);
            }

            estavaNoChao = estaNoChao;
        }

        // Detecta paredes escaláveis.
        tocandoParede = colisor.IsTouchingLayers(camadaParede);

        // Escalada.
        if (tocandoParede && vertical != 0 && !estaNoChao)
            estaEscalando = true;

        if (!tocandoParede || estaNoChao)
            estaEscalando = false;

        // Som contínuo da escalada.
        if (estaEscalando && somEscalada != null)
        {
            if (!audioEscalada.isPlaying)
                audioEscalada.Play();
        }
        else
        {
            if (audioEscalada.isPlaying)
                audioEscalada.Stop();
        }

        // Queda.
        if (estaNoChao || estaEscalando)
        {
            estaCaindo = false;
        }
        else if (rb.linearVelocity.y < -0.1f)
        {
            estaCaindo = true;
        }

        // Corrida.
        bool correndo = segurandoShift && !estaEscalando;
        float velocidadeAtual = correndo ? velocidadeCorrida : velocidade;

        // Animações.
        if (animator != null)
        {
            animator.SetFloat("Velocidade", Mathf.Abs(movimento));

            animator.SetBool(
                "Pulando",
                !estaNoChao &&
                !estaEscalando &&
                rb.linearVelocity.y > 0.1f
            );

            animator.SetBool("Caindo", estaCaindo);
            animator.SetBool("Escalando", estaEscalando);

            bool animandoCaminhada =
                estaNoChao && !estaEscalando && movimento != 0;

            animator.speed =
                correndo && animandoCaminhada
                ? multiplicadorAnimacaoCorrida
                : 1f;
        }

        // Direção do personagem.
        if (spriteRenderer != null && movimento != 0)
            spriteRenderer.flipX = movimento < 0;

        // Movimento e escalada.
        if (estaEscalando)
        {
            rb.gravityScale = 0;

            rb.linearVelocity = new Vector2(
                movimento * velocidade,
                vertical * velocidadeEscalada
            );
        }
        else
        {
            rb.gravityScale = 3;

            rb.linearVelocity = new Vector2(
                movimento * velocidadeAtual,
                rb.linearVelocity.y
            );
        }

        // Pulo.
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (estaEscalando)
            {
                estaEscalando = false;
                estaCaindo = false;
                rb.gravityScale = 3;

                rb.linearVelocity = new Vector2(
                    movimento * impulsoHorizontal,
                    0
                );

                rb.AddForce(
                    Vector2.up * forcaPuloEscalada,
                    ForceMode2D.Impulse
                );

                TocarSomPulo();
            }
            else if (estaNoChao || tocandoParede)
            {
                estaCaindo = false;

                rb.linearVelocity = new Vector2(
                    rb.linearVelocity.x,
                    0
                );

                rb.AddForce(
                    Vector2.up * forcaPulo,
                    ForceMode2D.Impulse
                );

                TocarSomPulo();
            }
        }
    }

    void TocarSomPulo()
    {
        if (somPulo != null)
            audioEfeitos.PlayOneShot(somPulo);
    }
}
