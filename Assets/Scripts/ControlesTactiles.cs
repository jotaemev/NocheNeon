using UnityEngine;

// Muestra u oculta los botones táctiles según la opción "Mostrar botones táctiles".
// Por defecto activados en móvil y desactivados en PC (ver OpcionesController).
public class ControlesTactiles : MonoBehaviour
{
    void OnEnable()
    {
        OpcionesController.alCambiarTactiles += Mostrar;
        Mostrar(PlayerPrefs.GetInt("tactiles", Application.isMobilePlatform ? 1 : 0) == 1);
    }

    void OnDisable() { OpcionesController.alCambiarTactiles -= Mostrar; }

    void Mostrar(bool visible)
    {
        foreach (Transform hijo in transform) hijo.gameObject.SetActive(visible);
        if (!visible) PlayerController.tactilH = 0f;
    }
}
