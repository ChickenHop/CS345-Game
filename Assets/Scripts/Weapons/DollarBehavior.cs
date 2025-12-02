using UnityEngine;

public class DollarBehavior : ProjectileBehavior
{
    public float rotationSpeed;
    public Rigidbody2D rb;
    void Start()
    {
        rotationSpeed = Random.Range(-rotationSpeed, rotationSpeed);
        rb.angularVelocity = rotationSpeed;
    }
    
    protected override void OnTriggerEnter2D(Collider2D other)
    {
        if (enemiesHit < pierce && other.CompareTag("Enemy"))
        {
            enemiesHit++;
            EnemyEntity entity = other.GetComponent<EnemyEntity>();
            if (entity != null)
            {
                Debug.Log("Damage: " + damage);
                entity.TakeDamage(damage);
            }
            if (enemiesHit >= pierce)
            {
                Destroy(gameObject);
            }
        }
    }
    
}
