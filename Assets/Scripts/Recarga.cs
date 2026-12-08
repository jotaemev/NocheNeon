using UnityEngine;

public class Recarga : MonoBehaviour
{
    public enum Tipo { Vida, Municion }
    public Tipo tipo = Tipo.Vida;
    public int cantidad = 25;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (tipo == Tipo.Vida) { other.GetComponent<VidaPlayer>().Curar(cantidad); Mensajes.Bueno("+" + cantidad + " vida"); }
        else { other.GetComponent<Disparo>().Recargar(cantidad); Mensajes.Bueno("+" + cantidad + " munición"); }
        AudioManager.Sfx("sfx_recarga");
        gameObject.SetActive(false);
    }
}