using UnityEngine;

public class DamageOnCollision : MonoBehaviour
{
    public float damage = 999f;
    public bool destroySelfAfterHit = false;

    private void OnTriggerEnter(Collider other)
    {
        TryDamage(other.gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        TryDamage(collision.gameObject);
    }

    private void TryDamage(GameObject hitObject)
    {
        Health health = hitObject.GetComponentInParent<Health>();

        // Ignore bullets/projectiles
        if (hitObject.GetComponentInParent<Projectile>() != null)
        {
            return;
        }

        if (health != null)
        {
            health.TakeDamage(damage);

            if (destroySelfAfterHit)
            {
                Destroy(gameObject);
            }
        }
    }
}