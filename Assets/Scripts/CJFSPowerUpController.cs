using UnityEngine;

public class CJFSPowerUpController : MonoBehaviour
{
    // Velocidad de desplazamiento del powerup
    [SerializeField] private float speed = 1.5f;
    // Límite de y para destruir el objeto si el jugdor no lo recoge. 
    [SerializeField] private float destroyHeight = -6f;
    // Índice de powerups.
    [SerializeField] private int powerUpIndex = 0;

    void Update()
    {
        // Desplazamiento vertical hacia abajo.
        transform.Translate(Vector3.down * speed * Time.deltaTime);

        // Si el jugador no lo recoge y llega a destroyHeight, se destruye.
        if (transform.position.y < destroyHeight)
        {
            Destroy(gameObject);
        }
    }

    // Detectamos las colisiones con el jugador.
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Entramos si el tag de la colisión es player y si el índice de powerups coincide con el de gamemanager.
        if (collision.CompareTag("Player") && GameManager.GetInstance().GetPowerUpIndex() == powerUpIndex)
        {
            // Referenciamos la variable al script de shipcontroller
            ShipController shipController = collision.GetComponent<ShipController>();

            /* Switch con:
            caso 1: doble disparo
            caso 2: escudo
            caso 3: triple disparo
            caso 4: vida extra            
            */
            switch (powerUpIndex)
            {
                case 0:
                    shipController.SetShootLevel(2);
                    break;

                case 1:
                    shipController.ActivateShield();
                    break;

                case 2:
                    shipController.SetShootLevel(3);
                    break;

                case 3:
                    GameManager.GetInstance().AddLife();
                    break;
            }

            // Aumentamos el índice para el siguiente powerup
            GameManager.GetInstance().NextPowerUp();

            // Lo destruímos al recogerlo.
            Destroy(gameObject);
        }
    }
}
