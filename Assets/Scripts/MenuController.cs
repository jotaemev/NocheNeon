using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    System.Collections.IEnumerator Start()   // el borde azul del primer botón ya no es solo estético
    {
        yield return null;   // espera un fotograma a que los layouts coloquen los botones
        SeleccionarPrimero();
    }

    void Update()
    {
        // si no hay nada seleccionado (por ejemplo tras hacer clic en el vacío), las flechas o Enter vuelven a seleccionar
        EventSystem es = EventSystem.current;
        if (es == null) return;
        GameObject sel = es.currentSelectedGameObject;
        if (sel != null && sel.activeInHierarchy) return;
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.UpArrow) ||
            Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.W) ||
            Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            SeleccionarPrimero();
    }

    void SeleccionarPrimero()   // el botón más alto de la pantalla
    {
        if (EventSystem.current == null) return;
        Button mejor = null;
        foreach (Selectable s in Selectable.allSelectablesArray)
        {
            Button b = s as Button;
            if (b == null || !b.interactable) continue;
            if (mejor == null || b.transform.position.y > mejor.transform.position.y) mejor = b;
        }
        if (mejor != null) EventSystem.current.SetSelectedGameObject(mejor.gameObject);
    }

    public void Jugar() { Time.timeScale = 1f; SceneManager.LoadScene("Nivel1"); }
    public void Salir() { Application.Quit(); }   // en el editor no hace nada
}
