using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Respuesta inmediata en los botones táctiles.
// - Al tocar, el botón se encoge y se aclara al instante (se ve que ha recibido el dedo).
// - Si accionAlPulsar es true (salto y disparo), la acción se ejecuta al tocar y no al soltar el dedo.
public class AlPulsar : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public bool accionAlPulsar;
    public float escalaPulsado = 0.9f;
    public float aclarado = 0.45f;

    private Button boton;
    private Image[] imagenes;
    private Color[] colores;
    private Vector3 escalaInicial;
    private bool pulsado;

    public void Preparar(bool alPulsar)
    {
        accionAlPulsar = alPulsar;
        boton = GetComponent<Button>();
        escalaInicial = transform.localScale;
        imagenes = GetComponentsInChildren<Image>(true);
        colores = new Color[imagenes.Length];
        for (int i = 0; i < imagenes.Length; i++) colores[i] = imagenes[i].color;
        if (accionAlPulsar && boton != null)
        {
            // el clic al soltar se desactiva: la acción ya se ha lanzado al tocar
            boton.transition = Selectable.Transition.None;
            boton.interactable = false;
        }
    }

    public void OnPointerDown(PointerEventData e)
    {
        if (pulsado || imagenes == null) return;
        pulsado = true;
        transform.localScale = escalaInicial * escalaPulsado;
        for (int i = 0; i < imagenes.Length; i++) imagenes[i].color = Color.Lerp(colores[i], Color.white, aclarado);
        if (accionAlPulsar && boton != null) boton.onClick.Invoke();
    }

    public void OnPointerUp(PointerEventData e)   { Restaurar(); }
    public void OnPointerExit(PointerEventData e) { Restaurar(); }
    void OnDisable()                              { Restaurar(); }

    void Restaurar()
    {
        if (!pulsado || imagenes == null) return;
        pulsado = false;
        transform.localScale = escalaInicial;
        for (int i = 0; i < imagenes.Length; i++) if (imagenes[i] != null) imagenes[i].color = colores[i];
    }
}
