using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 25f;
    public float damage = 50f;
    public float lifeTime = 3f;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        Hit(other.gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        Hit(collision.gameObject);
    }

    private void Hit(GameObject hitObject)
    {
        Debug.Log("Projectile hit: " + hitObject.name);

        Enemy enemy = hitObject.GetComponentInParent<Enemy>();

        if (enemy != null)
        {
            enemy.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}