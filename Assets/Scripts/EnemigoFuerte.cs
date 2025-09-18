using UnityEngine;

// enemigo fuerte que se mueve en zigzag y dispara proyectiles
public class EnemigoFuerte : Enemigo
{
    public float velocidad = 2f;       // velocidad de movimiento hacia abajo
    public float tiempoDisparo = 3f;   // tiempo entre disparos
    private float contadorDisparo;      // contador para controlar disparo
    public int dañoProyectil = 2;      // daño que hace su proyectil

    // metodo de movimiento, sobreescribe el abstracto
    public override void Mover()
    {
        // movimiento zigzag horizontal usando pingpong + movimiento vertical hacia abajo
        float x = Mathf.PingPong(Time.time * 2f, 2f) - 1f;
        transform.Translate(new Vector2(x, -velocidad * Time.deltaTime));
    }

    // metodo de ataque, sobreescribe el abstracto
    public override void Atacar()
    {
        contadorDisparo -= Time.deltaTime; // decrementa el contador
        if (contadorDisparo <= 0f)
        {
            if (proyectilPrefab != null && puntoDisparo != null)
            {
                // instancia el proyectil en el punto de disparo
                GameObject proj = Instantiate(proyectilPrefab, puntoDisparo.position, Quaternion.identity);
                Proyectil p = proj.GetComponent<Proyectil>();
                if (p != null)
                    p.daño = dañoProyectil; // asigna el daño del proyectil
            }
            contadorDisparo = tiempoDisparo; // reinicia el contador
        }
    }
}
