using System.Collections;
using UnityEngine;

public class PlayerHorseController : MonoBehaviour
{
    [Header("Controles")]
    public KeyCode jumpKey; // La tecla para saltar (Z o L)
    public GameObject ganado1;
    public GameObject ganado2;

    [Header("Estadísticas de Movimiento")]
    public float moveSpeed = 5f;        // Velocidad normal
    public float jumpForce = 10f;       // Fuerza del salto
    public float slowdownFactor = 0.5f; // Multiplicador de velocidad al chocar (0.5 = 50% más lento)
    public float slowdownDuration = 1.5f; // Duración de la ralentización en segundos

    [Header("Verificación de Suelo")]
    public Transform groundCheck;     // Un objeto vacío hijo del jugador, puesto a sus "pies"
    public LayerMask groundLayer;     // La capa del suelo
    public float groundCheckRadius = 0.2f;

    
    // Componentes y estado
    private Rigidbody2D rb;
    private float currentMoveSpeed;
    private bool isSlowed = false;
    public  bool isGrounded;
    private Animator anim;

    private bool gameWon = false; // Para evitar doble "win"

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentMoveSpeed = moveSpeed;
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (gameWon) return; // Si ya ganó, no hacer nada
        
        rb.velocity = new Vector2(currentMoveSpeed, rb.velocity.y);
       
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        anim.SetBool("isGrounded", isGrounded);
        
        if (Input.GetKeyDown(jumpKey) && isGrounded)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            
        }
        

    }

    // Colisiones
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (gameWon) return;

        // Si choca con un obstáculo y no está ya ralentizado
        if (other.CompareTag("Obstacle") && !isSlowed)
        {
            StartCoroutine(ApplySlowdown());
        }

        // Detección de la línea de meta
        if (other.CompareTag("FinishLine") && !gameWon)
        {
            WinGame();
            if (gameObject.name == "Player1")
            {
                ganado1.SetActive(true);
            }
            if (gameObject.name == "Player2")
            {
                ganado2.SetActive(true);
            }
        }
    }

    //Ralentización
    private IEnumerator ApplySlowdown()
    {
        isSlowed = true;
        currentMoveSpeed = moveSpeed * slowdownFactor; // Reducir velocidad

        anim.SetTrigger("Hit");

        Debug.Log(gameObject.name + " ¡chocó y va más lento!");

        // Esperar la duración de la penalización
        yield return new WaitForSeconds(slowdownDuration);

        // Volver a la normalidad
        currentMoveSpeed = moveSpeed;
        isSlowed = false;
    }

   
    private void WinGame()
    {
        gameWon = true;
        currentMoveSpeed = 0; // Detener al jugador
        rb.velocity = Vector2.zero; // Detener toda física
        anim.speed = 0;
       
        //ver que voy hacer para los puntos.
    }
}
