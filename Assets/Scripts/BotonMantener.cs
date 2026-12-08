using UnityEngine;
using UnityEngine.EventSystems;

// Botón táctil que se mantiene pulsado: mueve al jugador a la izquierda o a la derecha.
public class BotonMantener : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public float direccion = 1f;   // -1 = izquierda, 1 = derecha
    private bool pulsado;

    public void OnPointerDown(PointerEventData e) { pulsado = true; PlayerController.tactilH = direccion; }
    public void OnPointerUp(PointerEventData e)   { Soltar(); }
    public void OnPointerExit(PointerEventData e) { Soltar(); }
    void OnDisable()                              { Soltar(); }

    void Soltar()
    {
        if (!pulsado) return;
        pulsado = false;
        if (PlayerController.tactilH == direccion) PlayerController.tactilH = 0f;
    }
}
