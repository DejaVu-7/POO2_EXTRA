using UnityEngine;
using UnityEngine.SceneManagement;

// clase para cambiar de escena o salir del juego
public class CambioEscena : MonoBehaviour
{
    // metodo para cargar cualquier escena por nombre
    // se puede llamar desde botones de la UI
    public void CargarEscena(string nombreEscena)
    {
        SceneManager.LoadScene(nombreEscena);
    }

    // metodo para salir del juego
    public void Salir()
    {
        Debug.Log("Saliendo del juego..."); // mensaje en consola
        Application.Quit();                  // cierra la aplicacion
    }
}
