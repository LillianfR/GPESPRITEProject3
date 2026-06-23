using UnityEngine;

public class Health : MonoBehaviour
{
    public float maxHealth = 100f;

    [SerializeField]
    private float currentHealth;

    private DeathHandler deathHandler;

    private void Awake()
    {
        deathHandler = GetComponent<DeathHandler>();
    }

    private void Start()
    {
        currentHealth = maxHealth;
        Debug.Log(gameObject.name + " Health = " + currentHealth);
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        Debug.Log(gameObject.name + " took damage. Health = " + currentHealth);

        if (currentHealth <= 0)
        {
            if (deathHandler != null)
            {
                deathHandler.Die();
            }
            else
            {
                Debug.LogWarning(gameObject.name + " has no DeathHandler.");
            }

            currentHealth = maxHealth;
        }
    }

    public void Heal(float amount)
    {
        currentHealth += amount;

        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }

        Debug.Log(gameObject.name + " healed. Health = " + currentHealth);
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