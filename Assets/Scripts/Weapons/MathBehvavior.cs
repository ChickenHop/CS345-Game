using UnityEngine;

public class MathBehvavior : MonoBehaviour
{
    public int damage;
    public int pierce;
    public int enemiesHit = 0;
    public float speed;
    public float destroyAfterSeconds;
    public float damageModifier;
    public float prieceModifier;
    private Vector3 moveDirection;
    public AudioClip clip;
    
    void Update()
    {
        transform.position += moveDirection * speed * Time.deltaTime;
    }
    public void SetDirection(Vector3 direction)
    {
        moveDirection = direction.normalized; 
    }
    public void Initialize(int dmg, int pierce, float speed, float sacle)
    {
        this.damage = (int)(dmg * damageModifier);
        this.pierce= (int)(pierce * prieceModifier);
        this.speed = speed;
        this.transform.localScale= new Vector3(sacle, sacle, sacle);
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
                AudioManager.instance.PlaySound(clip, 1);
            }
            if (enemiesHit >= pierce)
            {
                Destroy(gameObject);
            }
        }
    }
}
