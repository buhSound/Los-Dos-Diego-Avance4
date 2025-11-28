using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.GameCenter;

public class DualManager : MonoBehaviour
{
    [Header("Referencias de Escenas")]
    public GameplaySpawner gameplaySpawner;
    public DualCharacter player1Char;
    public DualCharacter player2Char;

    [Header("Balance de Duelo")]
    public int normalDamage = 15;
    public int criticalDamage = 30;
    //public int failSelfDamge = 10; Por si queremos que se haga daño a si mismo

    private void Start()
    {
        StartCoroutine(ConnectEvents());

    }

    IEnumerator ConnectEvents()
    {
        yield return new WaitForEndOfFrame(); // Esperar a que todo se inicialice

        if(gameplaySpawner == null)
        {
            Debug.LogError("Falta asignar la referencia a GameplaySpawner en DualManager");
            yield break;
        }
        //Conexion Macheteado
        if(gameplaySpawner.skillCheckp1 != null)
        {
            gameplaySpawner.skillCheckp1.onGood.AddListener(Onp1_Good);
            gameplaySpawner.skillCheckp1.onPerfect.AddListener(Onp1_Perfect);
            gameplaySpawner.skillCheckp1.onFail.AddListener(Onp1_Fail);
        }

        else
        {
            Debug.LogWarning("No se encontro el SkillCheck del jugador 1 en DualManager");
        }

        //Conexion Huinco
        if(gameplaySpawner.skillCheckp2 != null)
        {
            gameplaySpawner.skillCheckp2.onGood.AddListener(Onp2_Good);
            gameplaySpawner.skillCheckp2.onPerfect.AddListener(Onp2_Perfect);
            gameplaySpawner.skillCheckp2.onFail.AddListener(Onp2_Fail);
        }
        else
        {
            Debug.LogWarning("No se encontro el SkillCheck del jugador 2 en DualManager");
        }

        Debug.Log("Eventos conectados en DualManager");
    }

    //Metodos de logica de respuesdta

    void Onp1_Good()
    {
        player1Char.PerformAttack();
        player2Char.TakeDamage(normalDamage);
    }
    void Onp1_Perfect()
    {
        // P1 Ataca crítico, P2 recibe mucho daño
        player1Char.PerformAttack(); // Podrías hacer una animacion diferente para criticos luego
        player2Char.TakeDamage(criticalDamage);
        Debug.Log("¡GOLPE CRÍTICO DEL JUGADOR 1!");
    }

    void Onp1_Fail()
    {
        // P1 Falló. Opcional: Se hace daño a sí mismo o queda aturdido
        // player1Char.TakeDamage(failSelfDamage); 
        Debug.Log("Jugador 1 falló el ataque.");
    }

    //logica de animacion personaje 2

    void Onp2_Good()
    {
        player2Char.PerformAttack();
        player1Char.TakeDamage(normalDamage);
    }

    void Onp2_Perfect()
    {
        player2Char.PerformAttack();
        player1Char.TakeDamage(criticalDamage);
        Debug.Log("¡GOLPE CRÍTICO DEL JUGADOR 2!");
    }

    void Onp2_Fail()
    {
        // player2Char.TakeDamage(failSelfDamage);
        Debug.Log("Jugador 2 falló el ataque.");
    }

    //aca pueden ir metodos para manejar el fin del duelo, victorias, derrotas, etc.
}
