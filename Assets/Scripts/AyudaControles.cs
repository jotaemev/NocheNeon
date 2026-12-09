using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

// Muestra las teclas en PC y el aviso de "Enter" en la pausa, el Game Over y la victoria.
// Se crea sola al cargar un nivel (no hace falta tocar la escena) y copia la fuente del HUD.
public class AyudaControles : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Registrar()
    {
        SceneManager.sceneLoaded += (escena, modo) => CrearSiEsNivel(escena.name);   // cada vez que se carga una escena
        CrearSiEsNivel(SceneManager.GetActiveScene().name);                         // la primera (por ejemplo, al probar un nivel en el editor)
    }

    static void CrearSiEsNivel(string nombre)
    {
        if (nombre != "Nivel1" && nombre != "Nivel2") return;
        if (FindAnyObjectByType<AyudaControles>() != null) return;
        new GameObject("AyudaControles").AddComponent<AyudaControles>();
    }

    void Start()
    {
        GameController gc = GameController.instance;
        if (gc == null || gc.hudPuntos == null) return;
        TMP_FontAsset fuente = gc.hudPuntos.font;

        if (!Application.isMobilePlatform)   // en el móvil ya están los botones táctiles
        {
            Etiqueta(gc.hudPuntos.canvas.rootCanvas.transform, "AyudaTeclas",
                "A / D o flechas: mover   ·   Espacio: saltar   ·   J: disparar   ·   Esc: pausa",
                30, fuente, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 24f),
                new Color(0.91f, 0.93f, 0.96f, 0.85f));
        }
        Aviso(gc.panelPausa, "Esc o Enter: continuar", fuente);
        Aviso(gc.panelGameOver, "Enter: reiniciar", fuente);
        Aviso(gc.panelVictoria, "Enter: continuar", fuente);
    }

    // Texto justo debajo de la caja del panel (si el panel es una capa a pantalla completa, usa su caja interior)
    static void Aviso(GameObject panel, string texto, TMP_FontAsset fuente)
    {
        if (panel == null) return;
        Transform destino = panel.transform;
        RectTransform rp = panel.GetComponent<RectTransform>();
        Canvas canvas = panel.GetComponentInParent<Canvas>();
        if (rp != null && canvas != null)
        {
            RectTransform rc = (RectTransform)canvas.rootCanvas.transform;
            if (rp.rect.width > rc.rect.width * 0.9f)   // capa que cubre toda la pantalla
            {
                RectTransform caja = null;
                foreach (Transform hijo in panel.transform)
                {
                    RectTransform r = hijo as RectTransform;
                    if (r == null) continue;
                    if (caja == null || r.rect.width * r.rect.height > caja.rect.width * caja.rect.height) caja = r;
                }
                if (caja != null) destino = caja;
            }
        }
        Etiqueta(destino, "AvisoTeclado", texto, 30, fuente,
            new Vector2(0.5f, 0f), new Vector2(0.5f, 1f), new Vector2(0f, -16f), new Color(0f, 0.9f, 1f, 1f));
    }

    static void Etiqueta(Transform padre, string nombre, string texto, float tam, TMP_FontAsset fuente,
                         Vector2 ancla, Vector2 pivote, Vector2 pos, Color color)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform));
        go.transform.SetParent(padre, false);
        go.AddComponent<LayoutElement>().ignoreLayout = true;   // no entra en los layouts del panel
        RectTransform rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = ancla;
        rt.pivot = pivote;
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(1500f, tam * 1.6f);
        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
        if (fuente != null) t.font = fuente;
        t.text = texto;
        t.fontSize = tam;
        t.color = color;
        t.alignment = TextAlignmentOptions.Center;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.raycastTarget = false;
    }
}
