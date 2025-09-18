using UnityEngine;

// enemigo rapido que se mueve rapido hacia abajo y dispara proyectiles frecuentes
public class EnemigoRapido : Enemigo
{
    public float velocidad = 5f;       // velocidad de movimiento hacia abajo
    public float tiempoDisparo = 1.5f; // tiempo entre disparos
    private float contadorDisparo;      // contador para controlar disparo

    // metodo de movimiento, sobreescribe abstracto
    public override void Mover()
    {
        transform.Translate(Vector2.down * velocidad * Time.deltaTime); // baja constantemente
    }

    // metodo de ataque, sobreescribe abstracto
    public override void Atacar()
    {
        contadorDisparo -= Time.deltaTime; // decrementa contador
        if (contadorDisparo <= 0f)
        {
            if (proyectilPrefab != null && puntoDisparo != null)
            {
                // instancia proyectil en el punto de disparo
                Instantiate(proyectilPrefab, puntoDisparo.position, Quaternion.identity);
            }
            contadorDisparo = tiempoDisparo; // reinicia contador
        }
    }
}
