using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Componente reutilizable de barra de vida. Va en el Slider de la barra (prefab BarraVida).
// Cambia de color a rojo cuando queda poca vida (y pulsa mientras dure), hace un destello blanco
// cada vez que el valor baja y, si se asigna, escribe "vida / maximo" en un texto.
[RequireComponent(typeof(Slider))]
public class BarraVida : MonoBehaviour
{
    public Color colorNormal = new Color32(0x00, 0xE5, 0xFF, 255);   // cian
    public Color colorBajo   = new Color32(0xFF, 0x3B, 0x4E, 255);   // rojo de peligro
    [Range(0f, 1f)] public float umbralBajo = 0.25f;
    public TMP_Text texto;   // opcional

    [Header("Feedback de daño")]
    public Color colorDestello = Color.white;
    public float duracionDestello = 0.3f;
    public float velocidadPulso = 6f;     // velocidad del pulso cuando queda poca vida

    private Slider slider;
    private Image relleno;
    private float ultimoValor;
    private float tiempoDestello;

    void Awake()
    {
        slider = GetComponent<Slider>();
        if (slider.fillRect != null) relleno = slider.fillRect.GetComponent<Image>();
    }

    void OnEnable()
    {
        if (slider == null) slider = GetComponent<Slider>();
        ultimoValor = slider.value;
        tiempoDestello = 0f;
        Refrescar();
    }

    void Update() { Refrescar(); }

    public float Fraccion { get { return slider.maxValue > 0f ? slider.value / slider.maxValue : 0f; } }

    void Refrescar()
    {
        if (slider == null) return;
        // destello al perder vida (usa tiempo real: también se ve con el juego en pausa)
        if (slider.value < ultimoValor) tiempoDestello = duracionDestello;
        ultimoValor = slider.value;
        if (tiempoDestello > 0f) tiempoDestello -= Time.unscaledDeltaTime;

        if (relleno != null)
        {
            bool bajo = Fraccion <= umbralBajo;
            Color c = bajo ? colorBajo : colorNormal;
            if (bajo && slider.value > 0f)   // pulso lento mientras queda poca vida
                c = Color.Lerp(colorBajo, colorDestello, 0.35f * (0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * velocidadPulso)));
            if (tiempoDestello > 0f)
                c = Color.Lerp(c, colorDestello, Mathf.Clamp01(tiempoDestello / duracionDestello));
            relleno.color = c;
        }
        if (texto != null) texto.text = Mathf.CeilToInt(slider.value) + " / " + Mathf.CeilToInt(slider.maxValue);
    }
}
