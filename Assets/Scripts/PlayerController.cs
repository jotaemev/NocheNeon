using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static float tactilH;   // -1, 0 o 1: lo ponen los botones táctiles ◄ ►

    public float velocidad = 6f;
    public float fuerzaSalto = 7f;
    private Rigidbody rb;
    private float movimientoH;
    private bool tocoSuelo;
    private bool saltoPedido;

    void Start() { rb = GetComponent<Rigidbody>(); tactilH = 0f; }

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
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, fuerzaSalto, 0);
            AudioManager.Sfx("sfx_salto");
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector3(movimientoH * velocidad, rb.linearVelocity.y, 0);
    }
}
