using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Enemy Stats")]
    public float maxHealth = 100f;
    public int scoreValue = 100;

    private float currentHealth;

    private void Start()
    {
        currentHealth = maxHealth;
        Debug.Log(gameObject.name + " Enemy Health = " + currentHealth);
    }

    public void TakeDamage(float amount)
    {
        Debug.Log(gameObject.name + " took damage: " + amount);

        currentHealth -= amount;

        Debug.Log(gameObject.name + " current health: " + currentHealth);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.PlayDamageSound();
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log(gameObject.name + " died!");

        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(scoreValue);
            GameManager.Instance.PlayDeathSound();
        }

        Destroy(gameObject);
    }

    public float GetCurrentHealth()
    {
        return currentHealth;
    }

    public float GetHealthPercent()
    {
        return currentHealth / maxHealth;
    }
}