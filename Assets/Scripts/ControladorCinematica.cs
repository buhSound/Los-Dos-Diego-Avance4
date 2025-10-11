using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// La clase para cada diapositiva sigue siendo la misma.
[System.Serializable]
public class DiapositivaCinematica
{
    public Sprite imagen;
    [TextArea(3, 10)]
    public string dialogo;
}

public class ControladorCinematica : MonoBehaviour
{
    public List<DiapositivaCinematica> diapositivas;
    public Image imagenCinematica;
    public TextMeshProUGUI textoDialogo;
    public float velocidadEscritura = 0.05f; // Puedes ajustar esta velocidad desde el Inspector.

    private int indiceActual = 0;
    private bool escribiendoTexto = false; //  Un "flag" para saber si el texto se está escribiendo.
    private Coroutine corutinaEscritura; // Referencia a la corutina para poder detenerla.

    void Start()
    {
        if (imagenCinematica == null || textoDialogo == null)
        {
            Debug.LogError("Asigna los componentes de UI (Imagen y Texto) en el Inspector.");
            return;
        }

        if (diapositivas.Count > 0)
        {
            MostrarDiapositiva(indiceActual);
        }
        else
        {
            TerminarCinematica();
        }
    }

    void Update()
    {
        // Si el jugador presiona la barra espaciadora...
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // ...y el texto se está escribiendo en este momento...
            if (escribiendoTexto)
            {
                // ...terminamos de escribirlo de golpe.
                TerminarDeEscribir();
            }
            else
            {
                // ...si no se está escribiendo, avanzamos a la siguiente diapositiva.
                AvanzarDiapositiva();
            }
        }
    }

    void AvanzarDiapositiva()
    {
        indiceActual++;

        if (indiceActual < diapositivas.Count)
        {
            MostrarDiapositiva(indiceActual);
        }
        else
        {
            TerminarCinematica();
        }
    }

    void MostrarDiapositiva(int indice)
    {
        DiapositivaCinematica diapositivaActual = diapositivas[indice];
        imagenCinematica.sprite = diapositivaActual.imagen;

        // Antes de empezar a escribir, nos aseguramos de detener cualquier corutina anterior si la hubiera.
        if (corutinaEscritura != null)
        {
            StopCoroutine(corutinaEscritura);
        }
        // Iniciamos la corutina que escribirá el texto letra por letra.
        corutinaEscritura = StartCoroutine(EscribirTexto(diapositivaActual.dialogo));
    }

    // Corutina para el efecto de máquina de escribir.
    IEnumerator EscribirTexto(string textoCompleto)
    {
        escribiendoTexto = true; // Activamos el flag
        textoDialogo.text = ""; // Limpiamos el texto al empezar

        // Recorremos cada letra del texto y la añadimos una por una.
        foreach (char letra in textoCompleto.ToCharArray())
        {
            textoDialogo.text += letra;
            yield return new WaitForSeconds(velocidadEscritura); // Esperamos un poquito antes de la siguiente letra.
        }

        escribiendoTexto = false; // Desactivamos el flag cuando terminamos.
    }

    //Método para mostrar el texto completo de inmediato.
    void TerminarDeEscribir()
    {
        // Si hay una corutina de escritura activa, la detenemos.
        if (corutinaEscritura != null)
        {
            StopCoroutine(corutinaEscritura);
        }
        // Mostramos el texto completo de la diapositiva actual.
        textoDialogo.text = diapositivas[indiceActual].dialogo;
        escribiendoTexto = false; // Desactivamos el flag.
    }

    void TerminarCinematica()
    {
        Debug.Log("La cinemática ha terminado.");
        gameObject.SetActive(false);
    }
}