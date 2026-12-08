using UnityEngine;
using UnityEngine.UI;

public class VidaPlayer : MonoBehaviour
{
    public int vidaMaxima = 100;
    public Slider barraVida;
    private int vida;
    private bool avisoPocaVida;

    void Start()
    {
        vida = vidaMaxima;
        ActualizarBarra();
    }

    void Update()
    {
        
    }

    public void RecibirDanio(int cantidad)
    {
        if (GameController.instance.juegoTerminado) return;
        vida = Mathf.Max(vida - cantidad, 0);
        if (vida > 0) AudioManager.Sfx("sfx_danio");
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
}
