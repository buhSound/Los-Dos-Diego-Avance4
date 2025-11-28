using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class HealthBar : MonoBehaviour
{
    [Header("UI References")]
    public Image fillImage; //barra de vida roja y verde
    
    public void UpdateBar(int currentHealt, int maxHealth)
    {
        if(fillImage == null) return;

        //calculo de porcentaje
        float fillValue = (float) currentHealt / (float)maxHealth;
        fillImage.fillAmount = fillValue;
    }
}
