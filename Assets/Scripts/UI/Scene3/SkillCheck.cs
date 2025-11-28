using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
public class SkillCheck : MonoBehaviour
{
    [Header("UI refs")]
    public RectTransform needle;
    public Image successArcImage;
    public Image perfectArcImage;
    public CanvasGroup canvasGroup;
    //public AudioSource audioSource;
    //public AudioClip successSound;
    //public AudioClip failSound;
    //public AudioClip perfectSound;

    [Header("SkillChecks Settings")]
    public KeyCode inputKey = KeyCode.Space;
    public float needleSpeed = 720f; // velocidad en grados por segundo
    public bool clockwise = true;   
    public float minSuccessAngle = 40f;
    public float maxSuccessAngle = 80f;
    public float perfectAngle = 12f;
    public float duration = 1.8f; //si stayOpenUntilPressed es true, este valor se ignora

    //todos estas opciones son de prueba y depuracion
    [Header("Behavior Options")]
    [Tooltip("Si true, el skillcheck PERMANECE hasta que el jugador presione (no expira por timeout).")]
    public bool stayOpenUntilPressed = false;
    [Tooltip("Si false, después de Good/Perfect/Fail NO se ocultará automáticamente.")]
    public bool autoHideAfterResult = true;

    public bool debugInfiniteMode = false;

    [Header("Precision Settings")]
    public float hitPadding = 2f;//margen de error en grados para considerar un acierto (se resta al size del arco)

    [Header("Visual Settings")]
    public Color successColor = new Color(1f, 0.9f, 0.2f, 0.75f);
    public Color perfectColor = new Color(1f, 1f, 1f, 0.9f);
    public Color failColor = new Color(1f, 0.2f, 0.2f, 0.9f);

    [Header("Events")]
    public UnityEvent onGood;
    public UnityEvent onPerfect;
    public UnityEvent onFail;

    //Estado interno
    private bool isActive = false;
    private float currentNeedleAngle = 0f;
    private float successStartAngle = 0f;
    private float successSize = 60f;
    private float perfectStartAngle = 0f;
    private float perfectSize = 12f;
    private float timer = 0f;

    void Awake()
    {
        if(canvasGroup != null)
            canvasGroup.alpha = 0f;
        gameObject.SetActive(false);
    }

    void Update()
    {
        if(!isActive)
            return;
        //Rotacion de la aguja
        float direction = clockwise ? -1f : 1f;
        currentNeedleAngle = (currentNeedleAngle + direction * needleSpeed * Time.unscaledDeltaTime) % 360f;
        if(needle != null)
            needle.localRotation = Quaternion.Euler(0f, 0f, currentNeedleAngle);

        //Comprobar input
        if(Input.GetKeyDown(inputKey))
        {
            EvaluatePress();
        }
        //timeout. Correcion al hacer pausa
        if(!stayOpenUntilPressed)
        {
            timer += Time.unscaledDeltaTime;
            if(timer >= duration)
            {
                Fail();
            }
        }
        Debug.DrawRay(needle.position, needle.up * 100f, Color.red);
        
    }

    public void Show()
    {
        //Tamaño y posicion del arco principal
        successSize = Random.Range(minSuccessAngle, maxSuccessAngle);
        successStartAngle = Random.Range(0f, 360f);

        //Asegurar perfect mas pequeño y centrado dentro del success
        perfectSize = Mathf.Clamp(perfectAngle, 1f, successSize);
        perfectStartAngle = successStartAngle + (successSize - perfectSize) / 2f;

        //configuracion de imagenes
        ConfigureArcImages(successArcImage, successStartAngle, successSize, successColor);
        ConfigureArcImages(perfectArcImage, perfectStartAngle, perfectSize, perfectColor);

        //Resetear aguja a un angulo random
        currentNeedleAngle = Random.Range(0f, 360f);
        if(needle != null)
            needle.localRotation = Quaternion.Euler(0f, 0f, currentNeedleAngle);

        timer = 0f;
        isActive = true;
        gameObject.SetActive(true);
        if (canvasGroup != null)
            canvasGroup.alpha = 1f;
    }

    public void ShowIndefinitely()
    {
        bool prev = stayOpenUntilPressed;
        stayOpenUntilPressed = true;
        Show();
    }

    public void CloseManually()
    {
        Hide();
    }
    public void Hide()
    {
        isActive = false;
        gameObject.SetActive(false);
        
    }

    private void ConfigureArcImages(Image img, float startAngle, float sizeAngle, Color color)
    {
        if(img == null)
            return;
        float fill = Mathf.Clamp01(sizeAngle / 360f);
        img.type = Image.Type.Filled;
        img.fillAmount = fill;
        img.color = color;
        img.rectTransform.localRotation = Quaternion.Euler(0f, 0f, startAngle);
        img.fillMethod = Image.FillMethod.Radial360;
        img.fillOrigin = 2; //top
        img.fillClockwise = true;
        img.rectTransform.localRotation = Quaternion.Euler(0f, 0f, startAngle);
    }

    private void EvaluatePress()
    {
        float angleDifference = Mathf.DeltaAngle(successStartAngle, currentNeedleAngle);

        // --- ZONA PERFECT ---
        // Calculamos la diferencia específica para el arco Perfect
        float perfectDiff = Mathf.DeltaAngle(perfectStartAngle, currentNeedleAngle);

        // Como dibujamos Clockwise (hacia atrás), el ángulo válido va desde 0 hasta -size.
        // Aplicamos el PADDING:
        // En lugar de ir de [0] a [-size], vamos de [-padding] a [-size + padding].
        bool inPerfect = (perfectDiff <= -hitPadding && perfectDiff >= -(perfectSize - hitPadding));

        // --- ZONA SUCCESS ---
        // Lo mismo para el arco normal
        bool inSuccess = (angleDifference <= -hitPadding && angleDifference >= -(successSize - hitPadding));

        if (inPerfect)
        {
            Perfect();
        }
        else if(inSuccess)
        {
            Good();
        }
        else
        {
            Fail();
        }
    }

    private bool IsAngleInRange(float angle, float startAngle, float sizeAngle)
    {
        angle = (angle + 360) % 360f;
        startAngle = (startAngle + 360) % 360f;
        float endAngle = (startAngle + sizeAngle) % 360f;

        if (sizeAngle >= 360f) return true;
        if(startAngle <= endAngle)
        {
            return angle >= startAngle && angle <= endAngle;
        }
        else
        {
            return angle >= startAngle || angle <= endAngle;
        }
    }

    private void Good()
    {
        FlashColor (successArcImage, successColor);
        onGood.Invoke();

        if (debugInfiniteMode)
        {
            StartCoroutine(RestartForDebug());
        }
        else
        {
            isActive = false;
            StartCoroutine(AutoHideAfter(0.25f));
        }
    }

    private void Perfect()
    {
        //audioSource.PlayOneShot(perfectSound);
        FlashColor(perfectArcImage, perfectColor);
        onPerfect.Invoke();

        if (debugInfiniteMode)
        {
            StartCoroutine(RestartForDebug());
        }
        else
        {
            isActive = false;
            StartCoroutine(AutoHideAfter(0.25f));
        }
    }

    private void Fail()
    {   
        //audioSource.PlayOneShot(failSound);
        FlashColor(successArcImage, failColor);
        onFail.Invoke();
        if(debugInfiniteMode)
        {
            StartCoroutine(RestartForDebug());
        }
        else
        {
            isActive = false;
            StartCoroutine(AutoHideAfter(0.25f));
        }
    }
    //pa probar el skillcheck sin tener que reabrirlo
    private IEnumerator RestartForDebug()
    {
        isActive = false;
        yield return new WaitForSecondsRealtime(0.5f);
        Show();
    }
    private IEnumerator AutoHideAfter(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        Hide();
    }
    private void FlashColor(Image img, Color flashColor)
    {
        if(img == null)
            return;
       img.color = flashColor;
    }
}
