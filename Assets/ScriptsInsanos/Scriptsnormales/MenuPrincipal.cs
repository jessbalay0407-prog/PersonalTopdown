using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    [SerializeField] private string gameScene = "SampleScene";
    [SerializeField] private string creditsScene = "Creditos";
    [SerializeField] private string menuScene = "MenuPrincipal";

    public void Jugar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameScene);
    }

    public void Creditos()
    {
        SceneManager.LoadScene(creditsScene);
    }

    public void VolverAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuScene);
    }

    public void Salir()
    {
        Debug.Log("Saliste del juego");
        Application.Quit();
    }
}
