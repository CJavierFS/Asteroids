using UnityEngine;

public class CJFSBossController : MonoBehaviour
{
    [SerializeField] private float verticalSpeed = 1.5f;
    [SerializeField] private float horizontalSpeed = 2f;
    [SerializeField] private float targetY = 3.5f;
    [SerializeField] private float minX = -2.5f;
    [SerializeField] private float maxX = 2.5f;
    [SerializeField] private float combatVerticalSpeed = 0.75f;
    [SerializeField] private float minY = 1.5f;
    [SerializeField] private float maxY = 3.5f;

    [SerializeField] private int maxHealth = 10;
    [SerializeField] private float combatDuration = 12f;

    [SerializeField] private GameObject shootPrefab;
    [SerializeField] private float shootInterval = 2f;
    [SerializeField] private float shootAngle = 25f;

    [SerializeField] private GameObject explosion;

    private bool hasEntered = false;
    private bool movingRight = true;
    private bool movingUp = false;

    private int currentHealth;
    private CJFSBossSpawner bossSpawner;
    private float combatTimer = 0f;
    private bool isEscaping = false;
    private float shootTimer = 0f;


    void Update()
    {
        if (!hasEntered)
        {
            transform.Translate(Vector3.down * verticalSpeed * Time.deltaTime);

            if (transform.position.y <= targetY)
            {
                hasEntered = true;
            }
        }
        else if (!isEscaping)
        {
            if (movingRight)
            {
                transform.Translate(Vector3.right * horizontalSpeed * Time.deltaTime);
            }
            else
            {
                transform.Translate(Vector3.left * horizontalSpeed * Time.deltaTime);
            }

            if (transform.position.x >= maxX)
            {
                movingRight = false;
            }

            if (transform.position.x <= minX)
            {
                movingRight = true;
            }

            if (movingUp)
            {
                transform.Translate(Vector3.up * combatVerticalSpeed * Time.deltaTime);
            }
            else
            {
                transform.Translate(Vector3.down * combatVerticalSpeed * Time.deltaTime);
            }

            if (transform.position.y >= maxY)
            {
                movingUp = false;
            }

            if (transform.position.y <= minY)
            {
                movingUp = true;
            }

            combatTimer += Time.deltaTime;

            if (combatTimer >= combatDuration)
            {
                isEscaping = true;
            }

            shootTimer += Time.deltaTime;

            if (shootTimer >= shootInterval)
            {
                Shoot();
                shootTimer = 0f;
            }
        }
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

    private void TakeDamage()
    {
        currentHealth--;

        if (currentHealth <= 0)
        {
            GameObject boosExplosion = Instantiate(explosion, transform.position, Quaternion.identity);
            boosExplosion.transform.localScale *= 3f;
            bossSpawner.BossFinished();
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Shoot"))
        {
            TakeDamage();
        }
    }

    public void Initialize(CJFSBossSpawner bossSpawnerIni, int maxHealthIni)
    {
        maxHealth = maxHealthIni;
        currentHealth = maxHealthIni;
        bossSpawner = bossSpawnerIni;
    }

    private void Shoot()
    {
        Instantiate(shootPrefab, transform.position, Quaternion.Euler(0, 0, -shootAngle));
        Instantiate(shootPrefab, transform.position, Quaternion.Euler(0, 0, 0));
        Instantiate(shootPrefab, transform.position, Quaternion.Euler(0, 0, shootAngle));
    }
}
