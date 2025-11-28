using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class DualCharacter : MonoBehaviour
{
    [Header("Estadisticas")]
    public string characterName = "Bandio'";
    public int maxHealth = 100;
    public int currentHealth;

    [Header("UI - Barra de Vida")]
    public HealthBar healthBar;


    [Header("Feedback visual")]
    public SpriteRenderer visualRenderer;
    public Color hurtColor = Color.red;
    public float attackMovementRange = 1.5f;
    public float attackDuration = 0.2f;


    private Vector3 initialPosition;
    private Color originalColor;
    private bool isDead = false;

    void Start()
    {
        //inicializar vida
        currentHealth = maxHealth;

        //guardar posicion inicial para volvoer despues de un ataque
        initialPosition = transform.position;

        if (visualRenderer == null)
        {
            visualRenderer = GetComponentInChildren<SpriteRenderer>();
        }
        if (visualRenderer != null)
        {
            originalColor = visualRenderer.color;
        }

        if(healthBar != null)
        {
            healthBar.UpdateBar(currentHealth, maxHealth);
        }
    }

    //Metodos de combate

    public void TakeDamage(int damage)
    {
        if (isDead) return;
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if(healthBar != null)
        {
            healthBar.UpdateBar(currentHealth, maxHealth);
        }
        Debug.Log($"{characterName} ha recibido {damage} de daño. Vida actual: {currentHealth}/{maxHealth}");

        StartCoroutine(FlashColor());

        if (currentHealth <= 0)
        {
            Die();
        }

    }

    public void PerformAttack()
    {
        if (isDead) return;
        //Debug.Log($"{characterName} ataca y causa {damage} de daño.");
        //Animacion de ataque
        StartCoroutine(AttackMovement());
    }

    public void PerformBlock()
    {
        if (isDead) return;
        Debug.Log($"{characterName} ha bloqueado el ataque.");
    }

    private void Die()
    {
        isDead = true;
        Debug.Log($"{characterName} ha muerto.");

        //Animacion de muete y cambio de escena

        transform.Rotate(0, 0, 90);
        if(visualRenderer != null)
            visualRenderer.color = Color.gray;
    }

    //Animaciones por codigo. COrrutinas o una wea asi
    private IEnumerator FlashColor()
    {
        if (visualRenderer == null) yield break;

        visualRenderer.color = hurtColor;
        yield return new WaitForSeconds(0.15f);
        visualRenderer.color = originalColor;
    }
    //Animacion de ataque, el personaje se mueve hacia adelante y vuelve
    private IEnumerator AttackMovement()
    {
        float direction = transform.position.x < 0 ? 1f : -1f;
        Vector3 targetPosition = initialPosition + new Vector3(attackMovementRange * direction, 0, 0);
        float elapsed = 0f;
        while (elapsed < attackDuration)
        {
            transform.position = Vector3.Lerp(initialPosition, targetPosition, elapsed / attackDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        elapsed = 0f;
        while (elapsed < attackDuration)
        {
            transform.position = Vector3.Lerp(targetPosition, initialPosition, elapsed / attackDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.position = initialPosition;
    }
}
