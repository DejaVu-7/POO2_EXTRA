using UnityEngine;

// clase para el proyectil que disparan los enemigos
public class ProyectilEnemigo : MonoBehaviour
{
    public float velocidad = 5f; // velocidad a la que se mueve hacia abajo
    public int daño = 1;          // daño que hace al jugador

    void Update()
    {
        // mueve el proyectil hacia abajo cada frame
        transform.Translate(Vector2.down * velocidad * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // si colisiona con algo que implemente IDamage y es un jugador
        IDamage obj = collision.GetComponent<IDamage>();
        if (obj != null && obj is Jugador)
        {
            obj.RecibirDano(daño); // aplica daño al jugador
            Destroy(gameObject);    // destruye el proyectil
        }
    }
}
