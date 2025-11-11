using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Variable de velocidad que puedes ajustar en el Inspector
    [Header("Configuración de Movimiento")]
    public float moveSpeed = 5f; // La velocidad 

    void Update()
    {
        float inputX = Input.GetAxisRaw("Horizontal"); // A/Izquierda (-1) o D/Derecha (1)
        float inputY = Input.GetAxisRaw("Vertical");   // S/Abajo (-1) o W/Arriba (1)

        Vector2 movement = new Vector2(inputX, inputY);

        movement.Normalize();

        Vector3 newPosition = transform.position + (Vector3)movement * moveSpeed * Time.deltaTime;

        transform.position = newPosition;
    }
}