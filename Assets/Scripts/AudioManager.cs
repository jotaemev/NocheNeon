using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Gestor de audio: se crea solo al arrancar el juego y sobrevive entre escenas.
// Carga los sonidos por nombre desde Assets/Resources/Audio (ver LEEME.txt en esa carpeta).
// Si un archivo no existe, simplemente no suena nada (no da error).
public class AudioManager : MonoBehaviour
{
    static AudioManager instance;
    AudioSource musica, efectos;
    readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Crear()
    {
        var go = new GameObject("AudioManager");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<AudioManager>();
    }

    void Awake()
    {
        musica = gameObject.AddComponent<AudioSource>();
        musica.loop = true;
        musica.playOnAwake = false;
        efectos = gameObject.AddComponent<AudioSource>();
        efectos.playOnAwake = false;
        AplicarVolumenes();
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    void OnDestroy() { SceneManager.sceneLoaded -= AlCargarEscena; }

    void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        AudioClip c = Clip(escena.name == "Menu" ? "musica_menu" : "musica_juego");
        if (c == null) { musica.Stop(); musica.clip = null; return; }
        if (musica.clip == c && musica.isPlaying) return;
        musica.clip = c;
        musica.Play();
    }

    void Update()
    {
        // sonido de clic en los botones de los menús (no en los botones táctiles "Btn...")
        if (!Input.GetMouseButtonDown(0) || EventSystem.current == null) return;
        var datos = new PointerEventData(EventSystem.current) { position = Input.mousePosition };
        var res = new List<RaycastResult>();
        EventSystem.current.RaycastAll(datos, res);
        foreach (var r in res)
        {
            var b = r.gameObject.GetComponentInParent<Button>();
            if (b == null) continue;
            if (b.interactable && !b.name.StartsWith("Btn")) Sfx("sfx_clic");
            break;
        }
    }

    AudioClip Clip(string nombre)
    {
        AudioClip c;
        if (!cache.TryGetValue(nombre, out c))
        {
            c = Resources.Load<AudioClip>("Audio/" + nombre);
            cache[nombre] = c;
        }
        return c;
    }

    void AplicarVolumenes()
    {
        musica.volume = PlayerPrefs.GetFloat("volMusica", 0.7f);
        efectos.volume = PlayerPrefs.GetFloat("volEfectos", 0.8f);
    }

    public static void ActualizarVolumenes() { if (instance != null) instance.AplicarVolumenes(); }

    public static void Sfx(string nombre)
    {
        if (instance == null) return;
        AudioClip c = instance.Clip(nombre);
        if (c != null) instance.efectos.PlayOneShot(c);
    }
}
