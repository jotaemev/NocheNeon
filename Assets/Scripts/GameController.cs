using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    public static GameController instance;
    public bool juegoTerminado;

    public GameObject panelGameOver;
    public GameObject panelVictoria;
    public GameObject panelPausa;
    bool pausado;
    public GameObject panelOpciones;

    void Awake()
    {
        instance = this;
        Time.timeScale = 1f;   // por si se llega aquí desde una pausa o un fin de juego
    }

    public void Jugar()          { Time.timeScale = 1f; SceneManager.LoadScene("Nivel1"); }
    public void Reiniciar()      { Time.timeScale = 1f; SceneManager.LoadScene(SceneManager.GetActiveScene().name); }
    public void SiguienteNivel() { Time.timeScale = 1f; SceneManager.LoadScene("Nivel2"); }
    public void VolverAlMenu()   { Time.timeScale = 1f; SceneManager.LoadScene("Menu"); }
    public void Salir()          { Application.Quit(); }   // en el editor no hace nada

    public void GameOver()
    {
        if (juegoTerminado) return;
        juegoTerminado = true;
        panelGameOver.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Victoria()
    {
        if (juegoTerminado) return;
        juegoTerminado = true;
        panelVictoria.SetActive(true);
        Time.timeScale = 0f;
    }

    

    void Update()
    {
        if (juegoTerminado) return;
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (panelOpciones.activeSelf) panelOpciones.SetActive(false);   // cierra Opciones y deja la pausa
            else AlternarPausa();
        }
    }

    public void AlternarPausa()
    {
        pausado = !pausado;
        panelPausa.SetActive(pausado);
        Time.timeScale = pausado ? 0f : 1f;
    }
}