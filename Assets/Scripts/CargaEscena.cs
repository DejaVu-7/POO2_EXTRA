using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

// clase para cargar una escena despues de un retraso
public class CargaEscena : MonoBehaviour
{
    public string nombreEscena; // nombre de la escena a cargar

    async void Start()
    {
        // espera 2 segundos antes de cambiar de escena (simula carga)
        await Task.Delay(2000);
        SceneManager.LoadScene(nombreEscena); // carga la escena
    }
}
