using UnityEngine;

/*
CJFSBossController
Responsabilidad:

- Gestionar la entrada, movimiento y escape del boss.
- Controlar su resistencia y recepción de daño.
- Generar disparos especiales en abanico.
- Notificar al spawner cuando el boss es derrotado o escapa.

Notas de diseño:

- El boss se mueve horizontal y verticalmente durante el combate.
- La duración del combate es limitada.
- La resistencia se establece desde CJFSBossSpawner.
- Si el jugador derrota al boss, recibe una recompensa de puntos.
*/

public class CJFSBossController : MonoBehaviour
{
    // Velocidad de entrada y escape.
    [SerializeField] private float verticalSpeed = 1.5f;
    // Velocidad horizontal durante el combate.
    [SerializeField] private float horizontalSpeed = 2f;
    // Posición Y en la que comienza el combate.
    [SerializeField] private float targetY = 3.5f;
    // Límites horizontales.
    [SerializeField] private float minX = -2.5f;
    [SerializeField] private float maxX = 2.5f;
    // Velocidad vertical durante el combate.
    [SerializeField] private float combatVerticalSpeed = 0.75f;
    // Límites verticales.
    [SerializeField] private float minY = 1.5f;
    [SerializeField] private float maxY = 3.5f;

    // Vida máxima y duración del combate.
    [SerializeField] private int maxHealth = 10;
    [SerializeField] private float combatDuration = 12f;

    // Prefab, intervalo y ángulo de los disparos.
    [SerializeField] private GameObject shootPrefab;
    [SerializeField] private float shootInterval = 2f;
    [SerializeField] private float shootAngle = 25f;

    // Prefab de la explosión.
    [SerializeField] private GameObject explosion;

    // Estado de entrada y direcciones de movimiento.
    private bool hasEntered = false;
    private bool movingRight = true;
    private bool movingUp = false;

    // Vida actual del boss.
    private int currentHealth;
    // Referencia al spawner del boss.
    private CJFSBossSpawner bossSpawner;
    // Temporizador de combate y estado de escape.
    private float combatTimer = 0f;
    private bool isEscaping = false;
    // Temporizador de disparo.
    private float shootTimer = 0f;


    void Update()
    {
        // Entrada del boss hasta alcanzar la posición establecida
        if (!hasEntered)
        {
            transform.Translate(Vector3.down * verticalSpeed * Time.deltaTime);

            if (transform.position.y <= targetY)
            {
                hasEntered = true;
            }
        }
        // Movimiento y deisparos durante el combate si no está huyendo
        else if (!isEscaping)
        {
            // Movimiento horizontal
            if (movingRight)
            {
                transform.Translate(Vector3.right * horizontalSpeed * Time.deltaTime);
            }
            else
            {
                transform.Translate(Vector3.left * horizontalSpeed * Time.deltaTime);
            }

            // Cambiar de dirección al llegar a los límites.
            if (transform.position.x >= maxX)
            {
                movingRight = false;
            }

            if (transform.position.x <= minX)
            {
                movingRight = true;
            }

            // Moivimiento vertical.
            if (movingUp)
            {
                transform.Translate(Vector3.up * combatVerticalSpeed * Time.deltaTime);
            }
            else
            {
                transform.Translate(Vector3.down * combatVerticalSpeed * Time.deltaTime);
            }

            // Cambiar de dirección al llegar a los límites.
            if (transform.position.y >= maxY)
            {
                movingUp = false;
            }

            if (transform.position.y <= minY)
            {
                movingUp = true;
            }

            // Iniicar el escape cuando se agota el tiempo de combate.
            combatTimer += Time.deltaTime;

            if (combatTimer >= combatDuration)
            {
                isEscaping = true;
            }

            // Disparar y reiniicar el temporizador.
            shootTimer += Time.deltaTime;

            if (shootTimer >= shootInterval)
            {
                Shoot();
                shootTimer = 0f;
            }
        }
        // Escape del boss por la parte superior de la pantalla.
        else
        {
            transform.Translate(Vector3.up * verticalSpeed * Time.deltaTime);

            if (transform.position.y >= 6)
            {
                bossSpawner.BossFinished();
                Destroy(gameObject);
            }
        }
    }

    // Reduce la vida del boss y gestiona su destrucción.
    private void TakeDamage()
    {
        currentHealth--;

        if (currentHealth <= 0)
        {
            // Instanciar la explosión y aumentar tamaño.
            GameObject bossExplosion = Instantiate(explosion, transform.position, Quaternion.identity);
            bossExplosion.transform.localScale *= 3f;

            // Notificar al spawner, sumar puntos y destruir el boss.
            bossSpawner.BossFinished();
            GameManager.GetInstance().AddScore(gameObject.tag);
            Destroy(gameObject);
        }
    }

    // Detecta los impactos de los disparos del jugador.
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Shoot"))
        {
            TakeDamage();
        }
    }

    // Inicializa la vida del boss y su referencia al spawner.
    public void Initialize(CJFSBossSpawner bossSpawnerIni, int maxHealthIni)
    {
        maxHealth = maxHealthIni;
        currentHealth = maxHealthIni;
        bossSpawner = bossSpawnerIni;
    }

    // Instancia 3 proyectiles en abanico.
    private void Shoot()
    {
        Instantiate(shootPrefab, transform.position, Quaternion.Euler(0, 0, -shootAngle));
        Instantiate(shootPrefab, transform.position, Quaternion.Euler(0, 0, 0));
        Instantiate(shootPrefab, transform.position, Quaternion.Euler(0, 0, shootAngle));
    }
}
