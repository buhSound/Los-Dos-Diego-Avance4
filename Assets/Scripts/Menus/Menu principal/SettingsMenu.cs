using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using Unity.Mathematics;

public class SettingsMenu : MonoBehaviour
{
    public AudioMixer mainMixer;
    public Slider volumeSlider;

    private void Start()
    {

        //cargar el volumen guardado al inicio
        //si no hay nada ocupar por defecto 1
        float savedVolumen = PlayerPrefs.GetFloat("MAsterVolumen", 1f);
        volumeSlider.value = savedVolumen;
        SetVolumen(savedVolumen);
     
    }

    public void SetVolumen(float volume)
    {
        //el volumen del audiomixer es logaritmico de -80 a 0 db
        //usamos una formula para convertirlo a un valor lineal para el slider
        float volumeInDb = Mathf.Log10(volume) * 20;

        //si el volumen en el slide es el minimo que el db sea -80db
        if(volume == 0)
        {
            volumeInDb = -80f;
        }

        mainMixer.SetFloat("MasterVolume", volumeInDb);

        //guardar volumen
        PlayerPrefs.SetFloat("MasterVolume", volume);
    }

}
