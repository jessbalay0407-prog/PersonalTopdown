using System.Collections;
using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Header("Duración")]
    [SerializeField] private float dayDuration = 40f;

    [Header("Spawners")]
    [SerializeField] private Spawner daySpawner;
    [SerializeField] private Spawner nightSpawner;

    [Header("Luz (opcional)")]
    [SerializeField] private Light sun;
    [SerializeField] private float dayIntensity = 1f;
    [SerializeField] private float nightIntensity = 0.1f;

    private void Start()
    {
        StartCoroutine(DayNightLoop());
    }

    private IEnumerator DayNightLoop()
    {
        while (true)
        {
            // DÍA
            Debug.Log("Amaneció");
            SetSun(dayIntensity);
            daySpawner.StartSpawning();

            yield return new WaitForSeconds(dayDuration);

            daySpawner.StopSpawning();

            // NOCHE
            Debug.Log("Anocheció: llegó la oleada");
            SetSun(nightIntensity);
            nightSpawner.StartSpawning();

            // La noche solo acaba cuando se derrota toda la oleada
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