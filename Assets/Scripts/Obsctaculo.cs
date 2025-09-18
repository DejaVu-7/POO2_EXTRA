using UnityEngine;

// clase para un obstaculo que puede recibir daño
public class Obstaculo : MonoBehaviour, IDamage
{
    public int vida = 3; // vida del obstaculo

    // metodo de la interfaz IDamage
    public void RecibirDano(int cantidad)
    {
        vida -= cantidad;          // resta vida segun el daño recibido
        if (vida <= 0)             // si la vida llega a 0
            Destroy(gameObject);   // destruye el obstaculo
    }
}
