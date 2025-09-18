using UnityEngine;
using UnityEngine.UI;
using TMPro;  // TextMeshPro

// clase para manejar la UI: vida y puntaje del jugador
public class UIManager : MonoBehaviour
{
    public Jugador jugador;          // referencia al jugador
    public TMP_Text puntajeText;     // texto para mostrar puntaje
    public Slider vidaBar;           // barra de vida
    public int puntajeMaximo = 100;  // puntaje necesario para ganar

    private int puntaje = 0;         // puntaje actual

    void OnEnable()
    {
        // suscribirse a evento de enemigos que se creen despues
        SpawnEnemigos.OnEnemigoCreado += AumentarPuntajeSuscripcion;
    }

    void OnDisable()
    {
        // desuscribirse para evitar errores al desactivar objeto
        SpawnEnemigos.OnEnemigoCreado -= AumentarPuntajeSuscripcion;
    }

    void Start()
    {
        vidaBar.maxValue = jugador.vida;
        vidaBar.value = jugador.vida;

        jugador.OnVidaCambiada += ActualizarVida; // actualiza barra al recibir daño

        // suscribirse a enemigos que ya existen en la escena
        Enemigo[] enemigos = Object.FindObjectsByType<Enemigo>(FindObjectsSortMode.None);
        foreach (var enemigo in enemigos)
            enemigo.OnEnemigoDestruido += AumentarPuntaje;

        ActualizarPuntajeUI(); // muestra puntaje inicial
    }

    void ActualizarVida(int nuevaVida)
    {
        vidaBar.value = nuevaVida; // actualiza barra de vida
    }

    void AumentarPuntaje(Enemigo enemigo)
    {
        puntaje += 10;              // suma puntaje por enemigo destruido
        ActualizarPuntajeUI();

        // si alcanza puntaje maximo, victoria
        if (puntaje >= puntajeMaximo)
            GameManager.Instance.Victoria();
    }

    void AumentarPuntajeSuscripcion(Enemigo enemigo)
    {
        // suscribe nuevos enemigos creados al aumento de puntaje
        enemigo.OnEnemigoDestruido += AumentarPuntaje;
    }

    void ActualizarPuntajeUI()
    {
        // actualiza el texto del puntaje en pantalla
        puntajeText.text = "Score: " + puntaje + " / " + puntajeMaximo;
    }
}
