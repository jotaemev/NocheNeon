using UnityEngine;
using UnityEngine.UI;

// Muestra u oculta los botones táctiles según la opción "Mostrar botones táctiles".
// Por defecto activados en móvil y desactivados en PC (ver OpcionesController).
public class ControlesTactiles : MonoBehaviour
{
    void Awake()
    {
        // respuesta inmediata: salto y disparo actúan al tocar; los cuatro botones se encogen al pulsarlos
        foreach (Button b in GetComponentsInChildren<Button>(true))
        {
            bool accion = b.name == "BtnSaltar" || b.name == "BtnDisparar";
            bool mover = b.name == "BtnIzquierda" || b.name == "BtnDerecha";
            if (!accion && !mover) continue;
            AlPulsar p = b.GetComponent<AlPulsar>();
            if (p == null) p = b.gameObject.AddComponent<AlPulsar>();
            p.Preparar(accion);
        }
    }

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
