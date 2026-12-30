using UnityEngine;

// DAY 1 - LESSON 3: the bullet flies forward
// DAY 2 - LESSON 1: the bullet hurts whatever it hits
public class Bullet : MonoBehaviour
{
    public float speed = 30f;
    public int damage = 1;

    void Start()
    {
        // Remove the bullet after 3 seconds
        Destroy(gameObject, 3f);
    }

    void Update()
    {
        transform.Translate(0, 0, speed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        Health health = other.GetComponent<Health>();

        if (health != null)
        {
            health.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}
