using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Componente reutilizable de barra de vida. Va en el Slider de la barra (prefab BarraVida).
// Cambia de color a rojo cuando queda poca vida y, si se asigna, escribe "vida / maximo" en un texto.
[RequireComponent(typeof(Slider))]
public class BarraVida : MonoBehaviour
{
    public Color colorNormal = new Color32(0x00, 0xE5, 0xFF, 255);   // cian
    public Color colorBajo   = new Color32(0xFF, 0x3B, 0x4E, 255);   // rojo de peligro
    [Range(0f, 1f)] public float umbralBajo = 0.25f;
    public TMP_Text texto;   // opcional

    private Slider slider;
    private Image relleno;

    void Awake()
    {
        slider = GetComponent<Slider>();
        if (slider.fillRect != null) relleno = slider.fillRect.GetComponent<Image>();
    }

    void OnEnable() { Refrescar(); }

    void Update() { Refrescar(); }

    public float Fraccion { get { return slider.maxValue > 0f ? slider.value / slider.maxValue : 0f; } }

    void Refrescar()
    {
        if (slider == null) return;
        if (relleno != null) relleno.color = Fraccion <= umbralBajo ? colorBajo : colorNormal;
        if (texto != null) texto.text = Mathf.CeilToInt(slider.value) + " / " + Mathf.CeilToInt(slider.maxValue);
    }
}
