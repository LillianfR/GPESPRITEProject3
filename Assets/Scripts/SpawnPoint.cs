using UnityEngine;

public enum SpawnType
{
    Astronaut,
    HealthPack,
    UFO,
    Meteor
}

public class SpawnPoint : MonoBehaviour
{
    [Header("Spawn Type")]
    public SpawnType spawnType;

    [HideInInspector]
    public bool hasSpawned = false;

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 1f);
    }
}