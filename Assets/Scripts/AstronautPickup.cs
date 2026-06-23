using UnityEngine;

public class AstronautPickup : MonoBehaviour
{
    public int scoreValue = 50;

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerPawn>() != null)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddScore(scoreValue);
                GameManager.Instance.PlayAstronautPickupSound();
            }

            Debug.Log("Astronaut picked up!");

            Destroy(gameObject);
        }
    }
}