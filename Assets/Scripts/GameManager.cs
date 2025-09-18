using UnityEngine;
using UnityEngine.SceneManagement;

// clase para manejar el estado del juego (game over o victoria)
public class GameManager : MonoBehaviour
{
    public static GameManager Instance; // singleton para acceder desde cualquier parte

    void Awake() { Instance = this; } // asigna la instancia

    public void GameOver()
    {
        SceneManager.LoadScene("GameOver"); // carga escena de game over
    }

    public void Victoria()
    {
        SceneManager.LoadScene("Victoria"); // carga escena de victoria
    }
}
