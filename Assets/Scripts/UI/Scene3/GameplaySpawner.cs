using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameplaySpawner : MonoBehaviour
{
    [Tooltip("Arrastra aquí el prefab SkillCheck_UI (Assets/Prefabs/SkillCheck_UI)")]
    public GameObject skillCheckPrefab;

    [Tooltip("Arrastra aquí el Canvas de la escena (opcional). Si se deja vacío, el prefab se instancia en la raíz de la escena.")]
    public Transform parentCanvas;

    [Tooltip("Si true, el prefab se convertirá en hijo del parentCanvas y se reseteará su transform UI (pos 0,0).")]
    public bool setAsChild = true;

    [Tooltip("Si true, llamará a Show() en el SkillCheck inmediatamente después de instanciar.")]
    public bool showOnInstantiate = true;

    [Header("Configuracion jugador 1")]
    public Transform p1SpawnPoint; 
    public KeyCode p1Key = KeyCode.A;

    [Header("Configuracion Jugador 2")]
    public Transform p2SpawnPoint;
    public KeyCode p2Key = KeyCode.L;

    public SkillCheck skillCheckp1;
    public SkillCheck skillCheckp2;

    void Start()
    {
        if (skillCheckPrefab == null)
        {
            Debug.LogWarning("falta asignar el prefab en GameplaySpawner");
            return;
        }

        skillCheckp1 = SpawnSkillCheck(p1SpawnPoint, p1Key, "SkillCheck_p1");

        skillCheckp2 = SpawnSkillCheck(p2SpawnPoint, p2Key, "SkillCheck_p2");
        // Instanciar el prefab (no usar parent en overload para poder forzar SetParent(false) luego)
        GameObject inst = Instantiate(skillCheckPrefab);

        // Si hemos pedido ponerlo bajo un Canvas, hacerlo ahora (con worldPositionStays = false)
        if (setAsChild && parentCanvas != null)
        {
            inst.transform.SetParent(parentCanvas, false);
        }

        // Asegurar transform UI correcto (si tiene RectTransform)
        var rt = inst.GetComponent<RectTransform>();
        if (rt != null)
        {
            rt.anchoredPosition = Vector2.zero;
            rt.localScale = Vector3.one;
            rt.localRotation = Quaternion.identity;
        }
        else
        {
            inst.transform.localPosition = Vector3.zero;
            inst.transform.localScale = Vector3.one;
            inst.transform.localRotation = Quaternion.identity;
        }

        // Buscar el componente SkillCheck y mostrarlo si corresponde
        var sc = inst.GetComponent<SkillCheck>();
        if (sc != null)
        {
            if (showOnInstantiate)
                sc.Show();
        }
        else
        {
            Debug.LogWarning("[SkillCheckSpawner] El prefab instanciado no contiene el componente SkillCheck.");
        }
    }

    SkillCheck SpawnSkillCheck(Transform parent, KeyCode key, string name)
    {
        GameObject inst = Instantiate(skillCheckPrefab);
        inst.name = name;

        //asigno padre y reseteo transform UI
        if (parent != null)
        {
            inst.transform.SetParent(parent, false);
        }
        //reseteo posicion para que quede centrado en el padre
        RectTransform rt = inst.GetComponent<RectTransform>();
        if(rt != null)
        {
            rt.anchoredPosition = Vector2.zero;
            rt.localScale = Vector3.one;          
        }

        //asigno la tecla
        SkillCheck sc = inst.GetComponent<SkillCheck>();
        if(sc != null)
        {
            sc.inputKey = key;
            if (showOnInstantiate)
                sc.Show();
        }
        else
        {
            Debug.LogWarning("[SkillCheckSpawner] El prefab instanciado no contiene el componente SkillCheck.");
        }
        return sc;
    }
}
