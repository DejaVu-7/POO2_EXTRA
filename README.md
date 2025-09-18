# POO2_EXTRA

# Space Game – Proyecto Unity 6 2D

## Descripción

Este es un proyecto de **shooter 2D de naves** desarrollado en **Unity 6**, donde el jugador controla una nave que dispara proyectiles para eliminar enemigos.


## Características principales

### 1. Polimorfismo

* Se creó una **clase base abstracta `Enemigo`** que define métodos como `Mover()` y `Atacar()`
* Existen diferentes tipos de enemigos que heredan de la clase base:

  * **EnemigoRápido:** se mueve rápido hacia abajo y dispara con frecuencia
  * **EnemigoFuerte:** se mueve más lento en zigzag y dispara proyectiles más potentes
* Esto permite que los enemigos compartan comportamiento común mientras cada tipo tiene su lógica propia

### 2. Interfaces

* Se implementó la interfaz **`IDamage`** para todos los objetos que pueden recibir daño:

  * Jugador
  * Enemigos
  * Obstáculos
* Esto permite tratar de manera uniforme cualquier objeto que pueda recibir daño

### 3. Manejo de Excepciones

* Se utiliza **try-catch** al cargar archivos de high score para prevenir errores si el archivo no existe:

  ```csharp
  try
  {
      string json = File.ReadAllText(ruta);
      return JsonUtility.FromJson<HighScoreData>(json).score;
  }
  catch (FileNotFoundException)
  {
      GuardarHighScore(0);
      return 0;
  }
  ```

### 4. Eventos y Delegados

* Se implementaron **eventos para la comunicación entre objetos**:

  * `OnVidaCambiada` en el jugador para actualizar la barra de vida
  * `OnEnemigoDestruido` en los enemigos para notificar al UIManager y actualizar el puntaje
* Los spawners de enemigos también usan eventos para suscribir enemigos recién creados al sistema de puntaje

### 5. Lectura y Escritura de Archivos

* Se guarda y carga el **high score del jugador** usando **JSON**:

  * `HighScoreManager.GuardarHighScore(int score)`
  * `HighScoreManager.CargarHighScore()`
* Esto permite mantener el puntaje más alto entre sesiones del juego

### 6. Programación Asíncrona

* Se implementó **async/await** para simular una **pantalla de carga** al inicio del juego:

  ```csharp
  async void Start()
  {
      await Task.Delay(2000); // simula 2 segundos de carga
      SceneManager.LoadScene(nombreEscena);
  }
  ```


## Controles

* **Moverse:** Flechas de dirección o WASD
* **Disparar:** Barra espaciadora

* 
## Objetivo del juego

* El jugador debe **sobrevivir y eliminar enemigos** hasta alcanzar el puntaje objetivo
* Se pierde si la vida del jugador llega a 0
* Se gana al alcanzar el puntaje máximo definido en el UIManager


## Estructura de carpetas recomendada

```
Assets/
│
├─ Scripts/
│   ├─ Enemigos/
│   ├─ Jugador/
│   ├─ UI/
│   ├─ Managers/
│
├─ Prefabs/
│   ├─ EnemigoRapido.prefab
│   ├─ EnemigoFuerte.prefab
│   ├─ Jugador.prefab
│   ├─ Proyectil.prefab
│
├─ Scenes/
│   ├─ Main.unity
│   ├─ GameOver.unity
│   ├─ Victoria.unity
```


## Requisitos

* Unity 6
* TextMeshPro instalado
* Conocimientos básicos de C# y Unity


