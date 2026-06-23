using System.Collections.Generic;
using UnityEngine;

public class LevelData : MonoBehaviour
{
    [Header("Player Ceiling")]
    public float maxPlayerY = 20f;

    [Header("Spawn Counts")]
    public int astronautsToSpawn = 3;
    public int healthPacksToSpawn = 3;
    public int ufosToSpawn = 2;
    public int meteorsToSpawn = 3;

    [Header("Prefabs")]
    public GameObject astronautPrefab;
    public GameObject healthPackPrefab;
    public GameObject ufoPrefab;
    public GameObject meteorPrefab;

    private List<SpawnPoint> spawnPoints = new List<SpawnPoint>();

    private void Awake()
    {
        spawnPoints.Clear();
        spawnPoints.AddRange(GetComponentsInChildren<SpawnPoint>());

        SpawnEntities();
    }

    private void SpawnEntities()
    {
        SpawnTypeEntities(SpawnType.Astronaut, astronautPrefab, astronautsToSpawn);
        SpawnTypeEntities(SpawnType.HealthPack, healthPackPrefab, healthPacksToSpawn);
        SpawnTypeEntities(SpawnType.UFO, ufoPrefab, ufosToSpawn);
        SpawnTypeEntities(SpawnType.Meteor, meteorPrefab, meteorsToSpawn);
    }

    private void SpawnTypeEntities(SpawnType type, GameObject prefab, int count)
    {
        if (prefab == null) return;

        List<SpawnPoint> validPoints = new List<SpawnPoint>();

        foreach (SpawnPoint point in spawnPoints)
        {
            if (point.spawnType == type && !point.hasSpawned)
            {
                validPoints.Add(point);
            }
        }

        for (int i = 0; i < count && validPoints.Count > 0; i++)
        {
            int randomIndex = Random.Range(0, validPoints.Count);

            SpawnPoint point = validPoints[randomIndex];

            Instantiate(
                prefab,
                point.transform.position,
                point.transform.rotation
            );

            point.hasSpawned = true;

            validPoints.RemoveAt(randomIndex);
        }
    }
}