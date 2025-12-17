using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Button_StartGame()
    {
        Debug.Log("Boton Jugar Presionado!");
        SceneManager.LoadScene(1);

    }

    public void Button_ConfirmQuit()
    {
        Debug.Log("Boton Salir Presionado!");
        Application.Quit();
    }

    public void Button_ReturnMenu()
    {
        Debug.Log("Boton Volver al Menú Presionado!");
        SceneManager.LoadScene(0);
    }

    public void Button_Continue()
    {
        Debug.Log("Boton Continuar Pulsado!");
        SceneManager.LoadScene(1);
    }
}
