using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    public float healAmount = 25f;

    void OnTriggerEnter(Collider other)
    {
        Health h = other.GetComponent<Health>();
        if (h != null)
        {
            h.Heal(healAmount);
            Destroy(gameObject);
        }
    }
}