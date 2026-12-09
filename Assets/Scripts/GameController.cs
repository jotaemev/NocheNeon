using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameController : MonoBehaviour
{
    public static GameController instance;
    public bool juegoTerminado;
    public static int puntos;   // se mantiene entre Nivel1 y Nivel2

    public GameObject panelGameOver;
    public GameObject panelVictoria;
    public GameObject panelPausa;
    bool pausado;
    float tFin;   // momento en que acabó la partida (para no reiniciar sin querer)
    public GameObject panelOpciones;
    public GameObject panelConfirmar;   // "¿Volver al menú? Perderás la partida"

    [Header("HUD (arriba a la derecha)")]
    public TMP_Text hudPuntos;
    public TMP_Text hudRecord;

    [Header("Paneles de fin (opcionales)")]
    public TMP_Text gameOverPuntos;
    public TMP_Text gameOverRecord;
    public TMP_Text victoriaPuntos;
    public TMP_Text victoriaRecord;
    public GameObject textoNuevoRecord;   // "¡Nuevo récord!" del panel de Victoria

    void Awake()
    {
        instance = this;
        Time.timeScale = 1f;
        Application.targetFrameRate = 60;   // Android limita a 30 FPS por defecto
    }

    void Start() { ActualizarHud(); }

    void ActualizarHud()
    {
        if (hudPuntos != null) hudPuntos.text = "PUNTOS " + puntos;
        if (hudRecord != null) hudRecord.text = "RÉCORD " + Mathf.Max(Estadisticas.Record, puntos);
    }

    void MostrarFin(TMP_Text txtPuntos, TMP_Text txtRecord)
    {
        if (txtPuntos != null) txtPuntos.text = "PUNTOS: " + puntos;
        if (txtRecord != null) txtRecord.text = "RÉCORD: " + Estadisticas.Record;
    }

    public void Jugar()          { puntos = 0; Time.timeScale = 1f; SceneManager.LoadScene("Nivel1"); }
    public void Reiniciar()      { puntos = 0; Time.timeScale = 1f; SceneManager.LoadScene("Nivel1"); }   // Game Over: vuelve al nivel 1 (tarea 006)
    public void SiguienteNivel() { Time.timeScale = 1f; SceneManager.LoadScene("Nivel2"); }
    public void VolverAlMenu()   { puntos = 0; Time.timeScale = 1f; SceneManager.LoadScene("Menu"); }
    public void Salir()          { Application.Quit(); }

    public void SumarPuntos(int cantidad) { puntos += cantidad; ActualizarHud(); }

    public void GameOver()
    {
        if (juegoTerminado) return;
        juegoTerminado = true;
        tFin = Time.unscaledTime;
        AudioManager.Sfx("sfx_gameover");
        Estadisticas.Guardar(puntos);
        MostrarFin(gameOverPuntos, gameOverRecord);
        panelGameOver.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Victoria()
    {
        if (juegoTerminado) return;
        juegoTerminado = true;
        tFin = Time.unscaledTime;
        AudioManager.Sfx("sfx_victoria");
        bool nuevoRecord = false;
        if (SceneManager.GetActiveScene().name == "Nivel2") nuevoRecord = Estadisticas.Guardar(puntos);
        MostrarFin(victoriaPuntos, victoriaRecord);
        if (textoNuevoRecord != null) textoNuevoRecord.SetActive(nuevoRecord);
        panelVictoria.SetActive(true);
        Time.timeScale = 0f;
    }

    void Update()
    {
        bool intro = Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter);

        if (juegoTerminado)
        {
            // teclado: Enter reinicia en el Game Over y sigue en la victoria (con una pequeña espera)
            if (intro && Time.unscaledTime - tFin > 0.5f)
            {
                if (panelGameOver.activeSelf) Reiniciar();
                else if (panelVictoria.activeSelf)
                {
                    if (SceneManager.GetActiveScene().name == "Nivel1") SiguienteNivel(); else VolverAlMenu();
                }
            }
            return;
        }

        bool hayOtroPanel = (panelConfirmar != null && panelConfirmar.activeSelf) || panelOpciones.activeSelf;
        if (Input.GetKeyDown(KeyCode.Escape) || (intro && pausado && !hayOtroPanel))   // Enter también sale de la pausa
        {
            if (panelConfirmar != null && panelConfirmar.activeSelf) CancelarVolverAlMenu();   // cierra la confirmación y vuelve a la pausa
            else if (panelOpciones.activeSelf) panelOpciones.SetActive(false);
            else AlternarPausa();
        }
    }

    public void PedirVolverAlMenu()     { panelPausa.SetActive(false); panelConfirmar.SetActive(true); }
    public void CancelarVolverAlMenu()  { panelConfirmar.SetActive(false); panelPausa.SetActive(true); }

    public void AlternarPausa()
    {
        pausado = !pausado;
        panelPausa.SetActive(pausado);
        Time.timeScale = pausado ? 0f : 1f;
    }
}