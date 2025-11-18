using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    // Variable de velocidad que puedes ajustar en el Inspector
    [Header("Configuración de Movimiento")]
    public float moveSpeed = 5f; // La velocidad 
    Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }
    void Update()
    {
        float inputX = Input.GetAxisRaw("Horizontal"); // A/Izquierda (-1) o D/Derecha (1)
        float inputY = Input.GetAxisRaw("Vertical");   // S/Abajo (-1) o W/Arriba (1)

        Vector2 movement = new Vector2(inputX, inputY);

        movement.Normalize();

        Vector3 newPosition = transform.position + (Vector3)movement * moveSpeed * Time.deltaTime;

        transform.position = newPosition;

        //mejoras
        if (inputX > 0)
        {
            if (transform.localScale.x < 0)
                transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
        }
        else if (inputX < 0)
        {
            if (transform.localScale.x > 0)
                transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
        }

        float speed = movement.magnitude;
        anim.SetFloat("Speed", speed);

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            SceneManager.LoadScene("MiniJuego1");
        }
    }


}