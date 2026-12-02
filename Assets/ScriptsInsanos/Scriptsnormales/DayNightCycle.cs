using System.Collections;
using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Header("Duración")]
    [SerializeField] private float dayDuration = 40f;

    [Header("Spawners")]
    [SerializeField] private Spawner daySpawner;
    [SerializeField] private Spawner nightSpawner;

    [Header("Oleadas de la noche")]
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private float timeAfterNight = 3f;

    [Header("Luz (opcional)")]
    [SerializeField] private Light sun;
    [SerializeField] private float dayIntensity = 1f;
    [SerializeField] private float nightIntensity = 0.1f;

    private void Start()
    {
        if (waveManager == null)
        {
            waveManager = FindFirstObjectByType<WaveManager>();
        }

        if (waveManager != null)
        {
            StartCoroutine(NightsWithWaves());
        }
        else
        {
            StartCoroutine(DayNightLoop());
        }
    }

    private IEnumerator NightsWithWaves()
    {
        for (int night = 0; night < waveManager.WaveCount; night++)
        {
            Debug.Log("Amaneció: día " + (night + 1));
            SetSun(dayIntensity);
            daySpawner.StartSpawning();

            float timer = dayDuration;
            while (timer > 0f)
            {
                if (waveManager.IsGameOver) { yield break; }

                waveManager.SetText("Día " + (night + 1) + " - anochece en " + Mathf.CeilToInt(timer));
                timer -= Time.deltaTime;
                yield return null;
            }

            daySpawner.StopSpawning();

            Debug.Log("Anocheció: llegó la oleada " + (night + 1));
            SetSun(nightIntensity);

            yield return waveManager.PlayWave(night);

            if (waveManager.IsGameOver) { yield break; }

            Debug.Log("Sobreviviste la noche " + (night + 1));
            waveManager.SetText("Sobreviviste la noche " + (night + 1));
            yield return new WaitForSeconds(timeAfterNight);
        }

        SetSun(dayIntensity);
        waveManager.ShowVictory();
    }

    private IEnumerator DayNightLoop()
    {
        while (true)
        {
            Debug.Log("Amaneció");
            SetSun(dayIntensity);
            daySpawner.StartSpawning();

            yield return new WaitForSeconds(dayDuration);

            daySpawner.StopSpawning();

            Debug.Log("Anocheció: llegó la oleada");
            SetSun(nightIntensity);
            nightSpawner.StartSpawning();

            while (!nightSpawner.IsWaveFinished())
            {
                yield return null;
            }

            Debug.Log("Sobreviviste la noche");
        }
    }

    private void SetSun(float intensity)
    {
        if (sun != null)
        {
            sun.intensity = intensity;
        }
    }
}
