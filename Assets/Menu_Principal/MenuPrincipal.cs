using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Salir()
    {
        Application.Quit();
    }
    public void Jugar()
    {
        SceneManager.LoadScene("hospital");
    
    }
}
