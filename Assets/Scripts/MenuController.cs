using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public void Jugar() { Time.timeScale = 1f; SceneManager.LoadScene("Nivel1"); }
    public void Salir() { Application.Quit(); }   // en el editor no hace nada
}