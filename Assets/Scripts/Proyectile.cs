using UnityEngine;

// clase para el proyectil del jugador
public class Proyectil : MonoBehaviour
{
    public float velocidad = 10f; // velocidad de movimiento hacia arriba
    public int daño = 1;           // daño que hace al objeto impactado

    void Update()
    {
        // mueve el proyectil hacia arriba cada frame
        transform.Translate(Vector2.up * velocidad * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // si colisiona con algo que implemente IDamage
        IDamage obj = collision.GetComponent<IDamage>();
        if (obj != null)
        {
            obj.RecibirDano(daño); // aplica daño
            Destroy(gameObject);    // destruye el proyectil
        }
    }
}
