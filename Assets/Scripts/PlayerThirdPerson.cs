using UnityEngine;

public class PlayerThirdPerson : MonoBehaviour
{
    #region ===== CONFIGURAÇÕES =====
    [Header("Movimentação")]
    [SerializeField] float velocidade;

    [Header("Pulo")]
    [SerializeField] float forcPulo;
    [SerializeField] int quantPulos;
    #endregion

    #region ===== VARIÁVEIS INTERNAS =====
    bool estaPulando = false;

    Rigidbody rb;
    Transform camera;
    #endregion

    #region ===== UNITY EVENTS =====

    // Executado ao iniciar o jogo
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        camera = Camera.main.transform;
    }

    // Executado a cada frame (ideal para input)
    void Update()
    {
        Jump();
    }

    // Executado em intervalo fixo (ideal para física)
    private void FixedUpdate()
    {
        Move();
    }

    // Detecta colisões
    private void OnCollisionEnter(Collision collision)
    {
        // Verifica se encostou no chão
        if (collision.gameObject.CompareTag("Floor"))
        {
            quantPulos = 1;        // Reseta quantidade de pulos
            estaPulando = false;   // Permite pular novamente
        }
    }

    #endregion

    #region ===== MOVIMENTAÇÃO =====

    /// <summary>
    /// Responsável por mover o jogador
    /// </summary>
    public void Move()
    {
        // Captura input do teclado
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        // Movimento simples (apenas para frente)
        if (x > 0 || z > 0 && !estaPulando)
        {
            Vector3 moveInputs = new Vector3(x, rb.linearVelocity.y, z);

            // Calcula movimento baseado na direção forward
            Vector3 moveFinal = transform.forward * moveInputs.magnitude * velocidade;

            // Aplica velocidade no Rigidbody
            rb.linearVelocity = new Vector3(moveFinal.x, rb.linearVelocity.y, moveFinal.z);
        }

        // Direção baseada na câmera
        var frente = camera.transform.TransformDirection(Vector3.forward);
        frente.y = 0;

        var direita = camera.TransformDirection(Vector3.right);

        // Combina direções
        Vector3 direcao = x * direita + z * frente;

        // Rotaciona o player na direção do movimento
        if ((x > 0 || z > 0) && direcao.magnitude > 0.1f)
        {
            Quaternion rotacaoLivre = Quaternion.LookRotation(direcao.normalized, transform.up);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.Euler(new Vector3(
                    transform.eulerAngles.x,
                    rotacaoLivre.eulerAngles.y,
                    transform.eulerAngles.z
                )),
                10 * Time.deltaTime
            );
        }
    }

    #endregion

    #region ===== PULO =====

    /// <summary>
    /// Responsável pelo sistema de pulo
    /// </summary>
    public void Jump()
    {
        // Verifica input e quantidade de pulos disponíveis
        if (Input.GetButtonDown("Jump") && quantPulos > 0)
        {
            // Aplica força no eixo Y
            rb.linearVelocity = new Vector3(
                rb.linearVelocity.x,
                forcPulo,
                rb.linearVelocity.z
            );

            quantPulos--;       // Consome um pulo
            estaPulando = true; // Marca que está no ar
        }
    }

    #endregion
}
