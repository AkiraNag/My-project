using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

// Move a esfera aplicando força física (Rigidbody) com WASD ou setas,
// conta pontos ao colidir com objetos de tag "Point" e mostra a tela de vitória.
[RequireComponent(typeof(Rigidbody))]
public class SphereMovement : MonoBehaviour
{
    public float force = 10f;        // intensidade do movimento, ajustável no Inspector
    public TMP_Text scoreText;       // texto da UI que mostra a pontuação
    public GameObject winPanel;      // painel "Você ganhou" (começa desativado)
    public int pointsToWin = 5;      // total de pontos para vencer (igual ao count do Spawner)

    [SerializeField] private int score;   // pontuação atual, visível no Inspector

    private Rigidbody rb;
    private Vector3 direction;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        // Mostra a pontuação inicial ao começar a cena
        UpdateScoreText();
    }

    void Update()
    {
        // Monta a direção: X = esquerda/direita, Z = frente/trás (WASD ou setas)
        direction = new Vector3(
            GetAxis(Key.A, Key.D, Key.LeftArrow, Key.RightArrow),
            0f,
            GetAxis(Key.S, Key.W, Key.DownArrow, Key.UpArrow));
    }

    void FixedUpdate()
    {
        // Aplica a força no motor de física (sempre no FixedUpdate)
        rb.AddForce(direction * force);
    }

    // Chamado pela física quando a esfera bate em outro colisor
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Point"))
        {
            score++;
            UpdateScoreText();
            Destroy(collision.gameObject);   // remove o ponto coletado

            if (score >= pointsToWin)
                Win();
        }
    }

    // Mostra a tela de vitória e pausa o jogo
    void Win()
    {
        winPanel.SetActive(true);
        Time.timeScale = 0f;   // congela o tempo: a física para
    }

    // Atualiza o texto da UI com a pontuação atual
    void UpdateScoreText()
    {
        scoreText.text = score + " pontos";
    }

    // Retorna -1, 0 ou +1 conforme as teclas pressionadas (cada direção tem duas opções)
    float GetAxis(Key negative, Key positive, Key negativeAlt, Key positiveAlt)
    {
        var k = Keyboard.current;
        float value = 0f;
        if (k[negative].isPressed || k[negativeAlt].isPressed) value -= 1f;
        if (k[positive].isPressed || k[positiveAlt].isPressed) value += 1f;
        return value;
    }
}
