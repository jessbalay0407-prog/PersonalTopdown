using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    private Coroutine spawningCoroutine;

    [Header("Spawning")]
    [SerializeField] private GameObject enemy;
    [SerializeField] private Transform[] positions;
    [SerializeField] private int amount = 5;
    [SerializeField] private float timeBetweenSpawns = 2.5f;
    [SerializeField] private bool chaseForever;

    private int enemiesAlive;

    
    public void StartSpawning()
    {
        if (spawningCoroutine != null) { return; }

        spawningCoroutine = StartCoroutine(Spawning());
    }

    public void StopSpawning()
    {
        if (spawningCoroutine != null)
        {
            StopCoroutine(spawningCoroutine);
            spawningCoroutine = null;
        }
    }

    
    public bool IsWaveFinished()
    {
        return spawningCoroutine == null && enemiesAlive <= 0;
    }

    private IEnumerator Spawning()
    {
        for (int i = 0; i < amount; i++)
        {
            int spawnIndex = Random.Range(0, positions.Length);

            GameObject newEnemy = Instantiate(enemy, positions[spawnIndex].position, Quaternion.identity);
            enemiesAlive++;

            if (newEnemy.TryGetComponent<Enemigo>(out Enemigo newEnemigo))
            {
                newEnemigo.Died += OnEnemyDied;

                if (chaseForever)
                {
                    newEnemigo.SetChaseForever();
                }
            }

            yield return new WaitForSeconds(timeBetweenSpawns);
        }

        spawningCoroutine = null;
    }

    private void OnEnemyDied()
    {
        enemiesAlive--;
    }
}