using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class WaveEntry
{
    public GameObject enemyPrefab;
    public int amount = 1;
}

[CreateAssetMenu(fileName = "Oleada", menuName = "ScriptableObjects/Oleada")]
public class WaveSO : ScriptableObject
{
    public string waveName;
    public float timeBetweenSpawns = 1.5f;
    public bool chaseForever = true;
    public List<WaveEntry> enemies = new List<WaveEntry>();
}
