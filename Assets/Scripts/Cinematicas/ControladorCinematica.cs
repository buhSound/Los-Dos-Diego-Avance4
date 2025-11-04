using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


// Ahora 'dialogos' es una lista de strings para permitir múltiples diálogos por imagen.
[System.Serializable]
public class DiapositivaCinematica
{
    public Sprite imagen;
    [TextArea(3, 5)]
    public List<string> dialogos;
}

public class ControladorCinematica : MonoBehaviour
{
    public List<DiapositivaCinematica> diapositivas;
    public Image imagenCinematica;
    public TextMeshProUGUI textoDialogo;
    public GameObject canvas;//aqui va el canvas de la logica de las cinematicas
    public float velocidadEscritura = 0.05f;

    private int indiceDiapositivaActual = 0;
    private int indiceDialogoActual = 0; //Para saber qué diálogo de la lista mostrar.
    private bool escribiendoTexto = false;
    private Coroutine corutinaEscritura;

    void Start()
    {
        if (imagenCinematica == null || textoDialogo == null)
        {
            Debug.LogError("Asigna los componentes de UI (Imagen y Texto) en el Inspector.");
            return;
        }

        if (diapositivas.Count > 0)
        {
            EmpezarCinematica();
        }
        else
        {
            TerminarCinematica();
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (escribiendoTexto)
            {
                TerminarDeEscribir();
            }
            else
            {
                // Ahora esta función decide si mostrar el siguiente diálogo o la siguiente diapositiva.
                Avanzar();
            }
        }
    }

    void EmpezarCinematica()
    {
        indiceDiapositivaActual = 0;
        indiceDialogoActual = 0;
        MostrarContenidoActual();
    }

    //LÓGICA DE AVANCE
    void Avanzar()
    {
        // Pasamos al siguiente diálogo en la lista de la diapositiva actual.
        indiceDialogoActual++;

        // ¿Hay más diálogos en esta misma diapositiva?
        if (indiceDialogoActual < diapositivas[indiceDiapositivaActual].dialogos.Count)
        {
            // Sí, entonces solo mostramos el siguiente diálogo sin cambiar de imagen.
            MostrarContenidoActual();
        }
        else // Si no hay más diálogos...
        {
            // ...pasamos a la siguiente diapositiva.
            indiceDiapositivaActual++;

            // ¿Hay más diapositivas en la cinemática?
            if (indiceDiapositivaActual < diapositivas.Count)
            {
                // Sí, entonces reseteamos el índice de diálogos a 0 y mostramos el contenido.
                indiceDialogoActual = 0;
                MostrarContenidoActual();
            }
            else
            {
                // Si no, la cinemática ha terminado.
                TerminarCinematica();
            }
        }
    }

    // Muestra la imagen y el diálogo correspondientes a los índices actuales.
    void MostrarContenidoActual()
    {
        DiapositivaCinematica diapositiva = diapositivas[indiceDiapositivaActual];
        string dialogo = diapositiva.dialogos[indiceDialogoActual];

        // Cambiamos la imagen solo si es la primera vez que se muestra (primer diálogo).
        if (indiceDialogoActual == 0)
        {
            imagenCinematica.sprite = diapositiva.imagen;
        }

        if (corutinaEscritura != null)
        {
            StopCoroutine(corutinaEscritura);
        }
        corutinaEscritura = StartCoroutine(EscribirTexto(dialogo));
    }

    IEnumerator EscribirTexto(string textoCompleto)// corutina 
    {
        escribiendoTexto = true;
        textoDialogo.text = "";//limpia 
        //recorre cada letra del texto
        foreach (char letra in textoCompleto.ToCharArray())
        {
            textoDialogo.text += letra;//se añande una letra
            yield return new WaitForSeconds(velocidadEscritura);//esto pausa la funcion durante unos segundos dado por velocidadEscritura
        }
        escribiendoTexto = false;
    }

    void TerminarDeEscribir()
    {
        if (corutinaEscritura != null)
        {
            StopCoroutine(corutinaEscritura);
        }
        textoDialogo.text = diapositivas[indiceDiapositivaActual].dialogos[indiceDialogoActual];
        escribiendoTexto = false;
    }

    void TerminarCinematica()
    {
        Debug.Log("La cinemática ha terminado.");
        canvas.SetActive(false);
    }
}