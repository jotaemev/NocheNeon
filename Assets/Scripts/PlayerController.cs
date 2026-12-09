using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static float tactilH;   // -1, 0 o 1: lo ponen los botones táctiles ◄ ►

    public float velocidad = 6f;
    public float fuerzaSalto = 7f;   // con la gravedad normal, el salto llega a fuerzaSalto²/(2·9,81) de altura

    [Header("Salto ágil (mismo alto, menos tiempo en el aire)")]
    public float gravedadSubida = 2f;   // multiplica la gravedad mientras sube
    public float gravedadCaida = 3f;    // multiplica la gravedad mientras cae

    [Header("Límites del nivel")]
    public float limiteIzquierdo = -19f;   // el suelo va de -20 a 20
    public float limiteDerecho = 19f;
    public float alturaCaida = -6f;        // por debajo de esta altura: Game Over

    private Rigidbody rb;
    private float movimientoH;
    private bool tocoSuelo;
    private bool saltoPedido;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.interpolation = RigidbodyInterpolation.Interpolate;   // movimiento suave entre pasos de física
        tactilH = 0f;
    }

    public void Saltar() { saltoPedido = true; }   // botón táctil ▲

    void Update()
    {
        if (Time.timeScale == 0f) { saltoPedido = false; return; }
        movimientoH = Mathf.Clamp(Input.GetAxis("Horizontal") + tactilH, -1f, 1f);
        tocoSuelo = Physics.Raycast(transform.position, Vector3.down, 0.6f);
        bool saltar = Input.GetKeyDown(KeyCode.Space) || saltoPedido;
        saltoPedido = false;
        if (saltar && tocoSuelo)
        {
            // misma altura de salto que antes: v·√(multiplicador) compensa la gravedad extra de la subida
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, fuerzaSalto * Mathf.Sqrt(gravedadSubida), 0);
            AudioManager.Sfx("sfx_salto");
        }

        // caída al vacío: Game Over
        if (transform.position.y < alturaCaida && !GameController.instance.juegoTerminado)
        {
            GameController.instance.GameOver();
            gameObject.SetActive(false);
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector3(movimientoH * velocidad, rb.linearVelocity.y, 0);

        // gravedad extra: sube y, sobre todo, cae más rápido, así el salto dura menos
        float extra = (rb.linearVelocity.y > 0f ? gravedadSubida : gravedadCaida) - 1f;
        rb.linearVelocity += Physics.gravity * extra * Time.fixedDeltaTime;

        // límites laterales: el jugador no puede salir del nivel
        Vector3 p = rb.position;
        if (p.x < limiteIzquierdo || p.x > limiteDerecho)
        {
            p.x = Mathf.Clamp(p.x, limiteIzquierdo, limiteDerecho);
            rb.position = p;
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0);
        }
    }
}
