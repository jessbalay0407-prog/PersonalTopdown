using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WaveManager : MonoBehaviour
{
    [Header("Oleadas")]
    [SerializeField] private List<WaveSO> waves = new List<WaveSO>();
    [SerializeField] private Transform[] spawnPositions;
    [SerializeField] private float timeBeforeFirstWave = 5f;
    [SerializeField] private float timeBetweenWaves = 5f;

    [Header("UI")]
    [SerializeField] private Text waveText;
    [SerializeField] private GameObject endPanel;
    [SerializeField] private string menuScene = "MenuPrincipal";

    private int enemiesAlive;
    private bool gameOver;
    private PlayerHealth playerHealth;

    public int WaveCount => waves.Count;
    public bool IsGameOver => gameOver;

    private void Start()
    {
        Time.timeScale = 1f;

        if (endPanel != null)
        {
            endPanel.SetActive(false);
        }

        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player != null)
        {
            playerHealth = player.GetComponent<PlayerHealth>();
        }

        if (playerHealth != null)
        {
            playerHealth.Died += OnPlayerDied;
        }

        if (FindFirstObjectByType<DayNightCycle>() == null)
        {
            StartCoroutine(RunWaves());
        }
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
        {
            playerHealth.Died -= OnPlayerDied;
        }

        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (gameOver && Input.GetKeyDown(KeyCode.R))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        if (gameOver && Input.GetKeyDown(KeyCode.M) && Application.CanStreamedLevelBeLoaded(menuScene))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(menuScene);
        }
    }

    private void OnPlayerDied()
    {
        if (gameOver) { return; }

        StopAllCoroutines();
        SetText("");
        ShowEndPanel("Moriste\n\nR para reintentar - M para ir al menú");
        Time.timeScale = 0f;
    }

    private void ShowEndPanel(string message)
    {
        gameOver = true;

        if (endPanel == null) { return; }

        Text endText = endPanel.GetComponentInChildren<Text>(true);
        if (endText != null)
        {
            endText.text = message;
        }

        endPanel.SetActive(true);
    }

    public void ShowVictory()
    {
        if (gameOver) { return; }

        Debug.Log("Fin de la demo técnica");
        SetText("");
        ShowEndPanel("¡Sobreviviste las " + waves.Count + " noches!\nFin de la demo técnica\n\nR para volver a jugar - M para ir al menú");
        Time.timeScale = 0f;
    }

    private IEnumerator RunWaves()
    {
        SetText("Prepárate...");
        yield return new WaitForSeconds(timeBeforeFirstWave);

        for (int w = 0; w < waves.Count; w++)
        {
            yield return PlayWave(w);

            if (w < waves.Count - 1)
            {
                SetText("Oleada " + (w + 1) + " superada");
                yield return new WaitForSeconds(timeBetweenWaves);
            }
        }

        ShowVictory();
    }

    public IEnumerator PlayWave(int index)
    {
        if (index < 0 || index >= waves.Count) { yield break; }

        WaveSO wave = waves[index];
        Debug.Log("Empieza la oleada " + (index + 1) + ": " + wave.waveName);
        SetText("Noche " + (index + 1) + " / " + waves.Count + " - " + wave.waveName);

        foreach (WaveEntry entry in wave.enemies)
        {
            for (int i = 0; i < entry.amount; i++)
            {
                if (gameOver) { yield break; }

                Spawn(entry.enemyPrefab, wave.chaseForever);
                yield return new WaitForSeconds(wave.timeBetweenSpawns);
            }
        }

        while (enemiesAlive > 0 && !gameOver)
        {
            yield return null;
        }

        if (!gameOver)
        {
            Debug.Log("Oleada " + (index + 1) + " superada");
        }
    }

    private void Spawn(GameObject prefab, bool chaseForever)
    {
        if (prefab == null || spawnPositions == null || spawnPositions.Length == 0) { return; }

        Transform position = spawnPositions[Random.Range(0, spawnPositions.Length)];
        GameObject newEnemy = Instantiate(prefab, position.position, Quaternion.identity);
        enemiesAlive++;

        if (newEnemy.TryGetComponent<Enemigo>(out Enemigo enemigo))
        {
            enemigo.Died += OnEnemyDied;

            if (chaseForever)
            {
                enemigo.SetChaseForever();
            }
        }
    }

    private void OnEnemyDied()
    {
        enemiesAlive--;
    }

    public void SetText(string text)
    {
        if (waveText != null)
        {
            waveText.text = text;
        }
    }
}
