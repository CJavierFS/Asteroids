using UnityEngine;

public class CJFSBossSpawner : MonoBehaviour
{
    [SerializeField] private GameObject boss;

    [SerializeField] private int[] bossScores = {1500, 4000, 7000, 12000, 20000};
    [SerializeField] private int baseHealth = 10;
    [SerializeField] private int healthIncrease = 2;

    private int bossIndex = 0;
    private bool isBoss = false;
    private CJFSBossController bossController;

    private GameManager gm;

    void Start()
    {
        gm = GameManager.GetInstance();
    }

    void Update()
    {
        if (!gm.IsGameOver() && !isBoss && bossIndex < bossScores.Length && gm.GetScore() >= bossScores[bossIndex])
        {
            SpawnBoss();
        }
    }

    private void SpawnBoss()
    {
        int healthBoss = baseHealth + bossIndex * healthIncrease;
        
        Vector3 position = new Vector3(0, 6, 0);

        GameObject newBoss = Instantiate(boss, position, Quaternion.identity);

        CJFSBossController bossController = newBoss.GetComponent<CJFSBossController>();

        bossController.Initialize(this, healthBoss);

        isBoss = true;
        bossIndex++;
    }

    public bool IsBossActive()
    {
        return isBoss;
    }

    public void BossFinished()
    {
        isBoss = false;
    }
}
