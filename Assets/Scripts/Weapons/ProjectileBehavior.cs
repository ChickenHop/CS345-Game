using UnityEngine;

public class ProjectileBehavior : MonoBehaviour
{
    public int damage;
    public int pierce;
    public int enemiesHit = 0;
    public float speed;
    public float destroyAfterSeconds;
    public AudioClip clip;

    public void Initialize(int dmg,int pierce, float speed, float scale)
    {
        this.damage = dmg;
        this.pierce = pierce;
        this.speed = speed;
        this.transform.localScale = new Vector3(scale, scale, scale);
    }
    
    protected virtual void Start()
    {
        Debug.Log("ProjectileBehavior Start");
        Destroy(gameObject, destroyAfterSeconds);
    }
    

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        if (enemiesHit < pierce && other.CompareTag("Enemy"))
        {
            enemiesHit++;
            EnemyEntity entity = other.GetComponent<EnemyEntity>();
            if (entity != null)
            {
                Debug.Log("Damage: " + damage);
                entity.TakeDamage(damage);
                AudioManager.instance.PlaySound(clip, 1);
            }
            if (enemiesHit >= pierce)
            {
                Destroy(gameObject);
            }
        }
    }
}
