using UnityEngine;

public class ProjectileBehavior : MonoBehaviour
{
    protected Vector3 direction;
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
        Destroy(gameObject, destroyAfterSeconds);
    }
    

    void OnTriggerEnter2D(Collider2D other)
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
