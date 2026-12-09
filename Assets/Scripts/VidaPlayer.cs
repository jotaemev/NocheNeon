using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class VidaPlayer : MonoBehaviour
{
    public int vidaMaxima = 100;
    public Slider barraVida;

    [Header("Parpadeo al recibir daño (solo visual, no da invulnerabilidad)")]
    public float duracionParpadeo = 0.8f;
    public float intervaloParpadeo = 0.08f;

    private int vida;
    private bool avisoPocaVida;
    private Renderer[] renderers;
    private Coroutine parpadeo;

    void Start()
    {
        vida = vidaMaxima;
        renderers = GetComponentsInChildren<Renderer>();
        ActualizarBarra();
    }

    void OnDisable() { MostrarModelo(true); parpadeo = null; }

    void Update()
    {
        
    }

    public void RecibirDanio(int cantidad)
    {
        if (GameController.instance.juegoTerminado) return;
        vida = Mathf.Max(vida - cantidad, 0);
        if (vida > 0)
        {
            AudioManager.Sfx("sfx_danio");
            if (parpadeo != null) StopCoroutine(parpadeo);   // un golpe nuevo reinicia el parpadeo
            parpadeo = StartCoroutine(Parpadear());
        }
        ActualizarBarra();
        if (vida > 0 && vida < vidaMaxima * 0.25f && !avisoPocaVida)
        {
            avisoPocaVida = true;
            Mensajes.Aviso("¡Poca vida! Busca una batería");
        }
        if (vida <= 0)
        {
            GameController.instance.GameOver();
            gameObject.SetActive(false);
        }
    }

    public void Curar(int cantidad)   // lo usarán las recargas
    {
        vida = Mathf.Min(vida + cantidad, vidaMaxima);
        ActualizarBarra();
        if (vida >= vidaMaxima * 0.25f) avisoPocaVida = false;
    }

    void ActualizarBarra() { barraVida.value = vida; }

    // El modelo de VOLT se apaga y se enciende rápido durante duracionParpadeo segundos.
    IEnumerator Parpadear()
    {
        float fin = Time.time + duracionParpadeo;
        bool visible = true;
        while (Time.time < fin)
        {
            visible = !visible;
            MostrarModelo(visible);
            yield return new WaitForSeconds(intervaloParpadeo);
        }
        MostrarModelo(true);
        parpadeo = null;
    }

    void MostrarModelo(bool visible)
    {
        if (renderers == null) return;
        foreach (Renderer r in renderers) if (r != null) r.enabled = visible;
    }
}
