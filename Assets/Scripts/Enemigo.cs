using UnityEngine;

// clase base abstracta para enemigos
// implementa IDamage para poder recibir daño
public abstract class Enemigo : MonoBehaviour, IDamage
{
    public int vida = 1;                // vida del enemigo
    public GameObject proyectilPrefab;   // prefab del proyectil que puede disparar
    public Transform puntoDisparo;       // punto desde donde dispara

    // delegado y evento para avisar cuando el enemigo es destruido
    public delegate void EnemigoDestruido(Enemigo enemigo);
    public event EnemigoDestruido OnEnemigoDestruido;

    // metodos abstractos que deben implementar las subclases
    public abstract void Mover();
    public abstract void Atacar();

    // metodo de la interfaz IDamage
    public void RecibirDano(int cantidad)
    {
        vida -= cantidad;            // resta vida segun daño recibido
        if (vida <= 0)
        {
            OnEnemigoDestruido?.Invoke(this); // dispara evento de destruccion
            Destroy(gameObject);              // destruye el enemigo
        }
    }

    void Update()
    {
        Mover();   // llama al metodo de movimiento
        Atacar();  // llama al metodo de ataque
    }
}
