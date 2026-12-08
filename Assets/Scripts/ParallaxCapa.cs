using UnityEngine;

// Capa de fondo infinita con parallax para la camara lateral de NOCHE NEON.
// Va en un GameObject con SpriteRenderer (la imagen de la capa).
// Se ajusta sola al alto que ve la camara a su distancia y se repite en horizontal.
public class ParallaxCapa : MonoBehaviour
{
    public Camera camara;                       // vacio = Camera.main
    [Range(0f, 1f)] public float factor = 0.5f; // 0 = pegada a la camara (cielo) · 1 = quieta en el mundo (suelo)
    public bool ajustarAlCampoDeVision = true;  // escala la capa para cubrir el alto visible
    public float exceso = 1.05f;                // margen para no ver bordes

    float anchoTile;                            // ancho de una repeticion en unidades del mundo
    Vector3 posInicial, camInicial;

    void Start()
    {
        if (camara == null) camara = Camera.main;
        var sr = GetComponent<SpriteRenderer>();
        Vector2 tam = sr.sprite.bounds.size;     // unidades locales de una repeticion

        if (ajustarAlCampoDeVision)
        {
            float d = Mathf.Abs(Vector3.Dot(transform.position - camara.transform.position, camara.transform.forward));
            float altoVisible = camara.orthographic ? 2f * camara.orthographicSize
                                                    : 2f * d * Mathf.Tan(camara.fieldOfView * 0.5f * Mathf.Deg2Rad);
            transform.localScale = Vector3.one * (altoVisible * exceso / tam.y);
        }

        anchoTile = tam.x * transform.lossyScale.x;
        float anchoVisible = 2f * (camara.orthographic ? camara.orthographicSize
            : Mathf.Abs(Vector3.Dot(transform.position - camara.transform.position, camara.transform.forward)) * Mathf.Tan(camara.fieldOfView * 0.5f * Mathf.Deg2Rad)) * camara.aspect;
        int lado = Mathf.CeilToInt(anchoVisible * exceso / anchoTile / 2f) + 1;

        // copias a izquierda y derecha para que siempre haya imagen
        for (int i = -lado; i <= lado; i++)
        {
            if (i == 0) continue;
            var go = new GameObject(name + "_copia" + i);
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(i * tam.x, 0f, 0f);
            var c = go.AddComponent<SpriteRenderer>();
            c.sprite = sr.sprite; c.sharedMaterial = sr.sharedMaterial; c.color = sr.color;
            c.sortingLayerID = sr.sortingLayerID; c.sortingOrder = sr.sortingOrder;
        }

        posInicial = transform.position;
        camInicial = camara.transform.position;
    }

    void LateUpdate()
    {
        Vector3 c = camara.transform.position;
        float x = posInicial.x + (c.x - camInicial.x) * (1f - factor);
        // saltar de repeticion en repeticion: no se nota porque la imagen es tileable
        x -= anchoTile * Mathf.Round((x - c.x) / anchoTile);
        float y = posInicial.y + (c.y - camInicial.y);
        transform.position = new Vector3(x, y, posInicial.z);
    }
}
