using UnityEngine;

public class ProjectileBehavior : MonoBehaviour
{
    public int damage;
    public int pierce;
    public int enemiesHit = 0;
    public float speed;
    public float destroyAfterSeconds;

    public void Initialize(int dmg,int pierce, float speed)
    {
        this.damage = dmg;
        this.pierce = pierce;
        this.speed = speed;
    }
    
    protected virtual void Start()
    {
        Debug.Log("ProjectileBehavior Start");
        Destroy(gameObject, destroyAfterSeconds);
    }
    

    protected void OnTriggerEnter2D(Collider2D other)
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
