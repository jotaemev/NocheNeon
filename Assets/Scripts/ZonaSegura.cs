using UnityEngine;

// Ajusta este RectTransform a la zona segura de la pantalla (muescas, bordes redondeados).
// En PC no cambia nada. Se pone en un objeto del Canvas que ocupe todo el Canvas (stretch).
[RequireComponent(typeof(RectTransform))]
public class ZonaSegura : MonoBehaviour
{
    private Rect ultima;
    private Vector2Int ultimaPantalla;

    void OnEnable() { Aplicar(); }

    void Update()
    {
        if (Screen.safeArea != ultima || ultimaPantalla.x != Screen.width || ultimaPantalla.y != Screen.height) Aplicar();
    }

    void Aplicar()
    {
        ultima = Screen.safeArea;
        ultimaPantalla = new Vector2Int(Screen.width, Screen.height);
        if (Screen.width <= 0 || Screen.height <= 0) return;

        Vector2 min = ultima.position;
        Vector2 max = ultima.position + ultima.size;
        min.x /= Screen.width;  min.y /= Screen.height;
        max.x /= Screen.width;  max.y /= Screen.height;

        var rt = (RectTransform)transform;
        rt.anchorMin = min;
        rt.anchorMax = max;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }
}
