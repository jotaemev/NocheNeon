using System.Collections;
using TMPro;
using UnityEngine;

// Mensajes cortos en pantalla (GDD 4.6). Va en el objeto TextoMensaje del Canvas.
public class Mensajes : MonoBehaviour
{
    public static Mensajes instance;
    public TMP_Text texto;
    public float duracion = 2.5f;

    static readonly Color naranja = new Color32(0xFF, 0x9F, 0x1C, 255);
    static readonly Color verde = new Color32(0x39, 0xFF, 0x14, 255);
    static readonly Color magenta = new Color32(0xFF, 0x2B, 0xD6, 255);

    Coroutine rutina;

    void Awake()
    {
        instance = this;
        if (texto == null) texto = GetComponent<TMP_Text>();
        texto.text = "";
    }

    public static void Aviso(string t)  { if (instance != null) instance.Mostrar(t, naranja); }
    public static void Bueno(string t)  { if (instance != null) instance.Mostrar(t, verde); }
    public static void Reto(string t)   { if (instance != null) instance.Mostrar(t, magenta); }

    void Mostrar(string t, Color c)
    {
        if (rutina != null) StopCoroutine(rutina);
        rutina = StartCoroutine(Rutina(t, c));
    }

    IEnumerator Rutina(string t, Color c)
    {
        texto.color = c;
        texto.text = t;
        yield return new WaitForSecondsRealtime(duracion);
        texto.text = "";
        rutina = null;
    }
}
