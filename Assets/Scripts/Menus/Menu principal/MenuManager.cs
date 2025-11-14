using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public GameObject panelMenuPrincipal;
    public GameObject panelConfiguraciones;
    public GameObject panelControles;
    public GameObject panelCreditos;

    public void Jugar()
    {
        SceneManager.LoadScene("ParteJugable1");
    }

    public void Salir()
    {
        Debug.Log("Saliendo del Juego...");
        Application.Quit();
    }

    public void AbrirConfiguraciones()
    {
        panelMenuPrincipal.SetActive(false);
        panelConfiguraciones.SetActive(true);
    }
    
    public void AbrirControles()
    {
        panelMenuPrincipal.SetActive(false);
        panelControles.SetActive(true);
    }

    public void AbrirCreditos()
    {
        panelMenuPrincipal.SetActive(false);
        panelCreditos.SetActive(true);
    }

    public void VolverAlMenuPrincipal()
    {
        //desactivar todo menos el menu principal
        panelConfiguraciones.SetActive(false);
        panelControles.SetActive(false);
        panelCreditos.SetActive(false);

        panelMenuPrincipal.SetActive(true);
    }


}
