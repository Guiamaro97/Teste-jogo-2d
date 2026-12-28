using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float velocidade = 8f;
    public float forcaPulo = 16f;
    public LayerMask camadaChao;

    Rigidbody2D rb;
    Collider2D col;
    float coyote;   // tempo para pular depois de sair da borda
    float buffer;   // memória do botão de pulo

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
    }

    void Update()
    {
        var tecla = Keyboard.current;
        if (tecla == null) return;

        float direcao = 0;
        if (tecla.aKey.isPressed || tecla.leftArrowKey.isPressed) direcao -= 1;
        if (tecla.dKey.isPressed || tecla.rightArrowKey.isPressed) direcao += 1;
        if (direcao != 0) transform.localScale = new Vector3(direcao, 1, 1);

        // Verifica uma faixa fina logo abaixo do jogador
        Bounds b = col.bounds;
        bool noChao = Physics2D.OverlapBox(
            new Vector2(b.center.x, b.min.y - 0.05f),
            new Vector2(b.size.x * 0.9f, 0.1f), 0, camadaChao);

        coyote = noChao ? 0.1f : coyote - Time.deltaTime;
        buffer = tecla.spaceKey.wasPressedThisFrame ? 0.1f : buffer - Time.deltaTime;

        Vector2 v = rb.linearVelocity;
        v.x = direcao * velocidade;

        if (buffer > 0 && coyote > 0)
        {
            v.y = forcaPulo;
            buffer = 0;
            coyote = 0;
        }

        // Soltar o botão cedo faz um pulo mais baixo
        if (tecla.spaceKey.wasReleasedThisFrame && v.y > 0)
            v.y *= 0.5f;

        rb.linearVelocity = v;
    }
}