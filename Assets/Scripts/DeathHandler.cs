using UnityEngine;

public class DeathHandler : MonoBehaviour
{
    public Transform respawnPoint;
    public float respawnHeightOffset = 5f;

    public void Die()
    {
        Debug.Log(gameObject.name + " died.");

        if (GameManager.Instance != null)
        {
            GameManager.Instance.LoseLife();
        }

        Respawn();
    }

    private void Respawn()
    {
        Vector3 newPosition = Vector3.up * respawnHeightOffset;

        if (respawnPoint != null)
        {
            newPosition = respawnPoint.position;
        }

        transform.position = newPosition;
        transform.rotation = Quaternion.identity;

        Rigidbody rb = GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}