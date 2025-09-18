using UnityEngine;

// clase para spawnear enemigos en intervalos de tiempo
public class SpawnEnemigos : MonoBehaviour
{
    public GameObject[] enemigosPrefabs; // array de prefabs de enemigos
    public float tiempoSpawn = 2f;       // tiempo entre cada spawn

    // delegado y evento para avisar cuando se crea un enemigo
    public delegate void EnemigoCreado(Enemigo enemigo);
    public static event EnemigoCreado OnEnemigoCreado;

    private float contadorSpawn; // contador para controlar el tiempo

    void Update()
    {
        contadorSpawn -= Time.deltaTime; // decrementa el contador
        if (contadorSpawn <= 0f)
        {
            Spawn();               // llama al metodo spawn
            contadorSpawn = tiempoSpawn; // reinicia el contador
        }
    }

    void Spawn()
    {
        if (enemigosPrefabs.Length == 0) return; // si no hay prefabs, no hace nada

        int indice = Random.Range(0, enemigosPrefabs.Length); // elige enemigo aleatorio
        GameObject enemigoGO = Instantiate(enemigosPrefabs[indice], transform.position, Quaternion.identity); // instancia enemigo

        Enemigo enemigo = enemigoGO.GetComponent<Enemigo>();
        if (enemigo != null)
        {
            OnEnemigoCreado?.Invoke(enemigo); // avisa que se creo un enemigo
        }
    }
}
