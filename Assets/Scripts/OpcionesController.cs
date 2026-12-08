using UnityEngine;
using UnityEngine.UI;

public class OpcionesController : MonoBehaviour
{
    public static System.Action<bool> alCambiarTactiles;   // avisa a ControlesTactiles

    public Slider musica, efectos;
    public Toggle tactiles, pantallaCompleta;

    void OnEnable()   // carga los valores al abrir
    {
        musica.SetValueWithoutNotify(PlayerPrefs.GetFloat("volMusica", 0.7f));
        efectos.SetValueWithoutNotify(PlayerPrefs.GetFloat("volEfectos", 0.8f));
        tactiles.SetIsOnWithoutNotify(PlayerPrefs.GetInt("tactiles", Application.isMobilePlatform ? 1 : 0) == 1);
        pantallaCompleta.SetIsOnWithoutNotify(PlayerPrefs.GetInt("pantallaCompleta", Application.isMobilePlatform ? 0 : 1) == 1);
    }

    public void CambiarMusica(float v)          { PlayerPrefs.SetFloat("volMusica", v); AudioManager.ActualizarVolumenes(); }
    public void CambiarEfectos(float v)         { PlayerPrefs.SetFloat("volEfectos", v); AudioManager.ActualizarVolumenes(); }
    public void CambiarTactiles(bool v)         { PlayerPrefs.SetInt("tactiles", v ? 1 : 0); alCambiarTactiles?.Invoke(v); }
    public void CambiarPantallaCompleta(bool v) { PlayerPrefs.SetInt("pantallaCompleta", v ? 1 : 0); Screen.fullScreen = v; }

    public void Cerrar() { PlayerPrefs.Save(); gameObject.SetActive(false); }
}