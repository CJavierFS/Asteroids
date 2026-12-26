using UnityEngine;

/*
CJFSBossSpawner
Responsabilidad:

- Gestionar la aparición de los bosses según la puntuación del jugador.
- Incrementar progresivamente la resistencia de cada boss.
- Controlar si existe un boss activo para suspender temporalmente
  la generación de enemigos normales.

Notas de diseño:

- Solo puede existir un boss activo simultáneamente.
- La resistencia aumenta progresivamente con cada aparición.
- Los enemigos normales dejan de generarse durante el combate.
- Al destruirse o escapar el boss, se reanuda la generación de enemigos.
- Las puntuaciones y la resistencia son configurables desde el Inspector.
*/

public class CJFSBossSpawner : MonoBehaviour
{
    // Prefab del boss.
    [SerializeField] private GameObject boss;
    // Puntuación en la que aparecen los bosses.
    [SerializeField] private int[] bossScores = {1500, 4000, 7000, 12000, 20000};
    // Salud inicial del boss.
    [SerializeField] private int baseHealth = 25;
    // Incremento de vida del boss según la aparición del boss.
    [SerializeField] private int healthIncrease = 5;

    // Índice de la lista bossscores.
    private int bossIndex = 0;
    // Bool si hay boss.
    private bool isBoss = false;
    // Referencia al gestor del juego.
    private GameManager gm;

    void Start()
    {
        gm = GameManager.GetInstance();
    }

    void Update()
    {
        /* Comprobar si se cumplen las condiciones para generar un boss:
        1. La partida no ha terminado.
        2. No existe otro boss activo.
        3. Quedan bosses disponibles en el array.
        4. El jugador ha alcanzado la puntuación requerida.
        */
        if (!gm.IsGameOver() && !isBoss && bossIndex < bossScores.Length && gm.GetScore() >= bossScores[bossIndex])
        {
            SpawnBoss();
        }
    }

    // Genera un nuevo boss y configura su resistencia.
    private void SpawnBoss()
    {
        // Calcular la vida del boss actual.
        int healthBoss = baseHealth + bossIndex * healthIncrease;
        
        // Posición de aparición encima de la pantalla.
        Vector3 position = new Vector3(0, 6, 0);

        // Inicializar el boss y guardar la referencia del objeto
        GameObject newBoss = Instantiate(boss, position, Quaternion.identity);

        // Otener el controlador del boss instanciado.
        CJFSBossController bossController = newBoss.GetComponent<CJFSBossController>();

        // Instanciar el boss con su vida y referencia al spawner.
        bossController.Initialize(this, healthBoss);

        // Marcar el boss activo y avanzar al índice del siguiente.
        isBoss = true;
        bossIndex++;
    }


    // Devuelve el estado acutal del boss.
    public bool IsBossActive()
    {
        return isBoss;
    }

    // Se ejecuta cuando se derrota o escapa el boss.
    public void BossFinished()
    {
        isBoss = false;
    }
}
