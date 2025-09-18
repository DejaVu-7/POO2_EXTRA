using UnityEngine;

// clase para controlar al jugador
// implementa IDamage para poder recibir daño
public class Jugador : MonoBehaviour, IDamage
{
    public int vida = 3;                   // vida del jugador
    public float velocidad = 5f;           // velocidad de movimiento
    public GameObject proyectilPrefab;      // prefab del proyectil del jugador
    public Transform puntoDisparo;          // punto desde donde dispara

    // delegado y evento para avisar cambios en la vida
    public delegate void VidaCambiada(int nuevaVida);
    public event VidaCambiada OnVidaCambiada;

    // limites de la pantalla
    private float minX, maxX, minY, maxY;

    void Start()
    {
        // calcular limites de la pantalla segun la camara
        Camera cam = Camera.main;
        Vector2 esquinaInferior = cam.ViewportToWorldPoint(new Vector2(0, 0));
        Vector2 esquinaSuperior = cam.ViewportToWorldPoint(new Vector2(1, 1));

        minX = esquinaInferior.x + 0.5f; // margen del sprite
        maxX = esquinaSuperior.x - 0.5f;
        minY = esquinaInferior.y + 0.5f;
        maxY = esquinaSuperior.y - 0.5f;
    }

    void Update()
    {
        Mover();     // controla movimiento
        Disparar();  // controla disparo
    }

    void Mover()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 movimiento = new Vector3(h, v, 0) * velocidad * Time.deltaTime;
        transform.position += movimiento;

        // limitar dentro de la pantalla
        float x = Mathf.Clamp(transform.position.x, minX, maxX);
        float y = Mathf.Clamp(transform.position.y, minY, maxY);
        transform.position = new Vector3(x, y, 0);
    }

    void Disparar()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // instancia un proyectil en el punto de disparo
            Instantiate(proyectilPrefab, puntoDisparo.position, Quaternion.identity);
        }
    }

    // metodo de la interfaz IDamage
    public void RecibirDano(int cantidad)
    {
        vida -= cantidad;                // resta vida
        OnVidaCambiada?.Invoke(vida);    // actualiza barra de vida o UI

        if (vida <= 0)
            GameManager.Instance.GameOver(); // llama game over si vida llega a 0
    }
}
