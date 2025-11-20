using UnityEngine;

public class ProjectileBehavior : MonoBehaviour
{
    protected Vector3 direction;
    public Collider2D collider;
    public int damage;
    public float destroyAfterSeconds;

    public void Initialize(int dmg)
    {
        this.damage = dmg;
        Debug.Log("Damge is set to"+ this.damage);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        Destroy(gameObject, destroyAfterSeconds);
    }

    public void DirectionChecker(Vector3 dir)
    {
        direction = dir;
        float dirx = direction.x;
        float diry = direction.y;

        Vector3 scale = transform.localScale;
        Vector3 rotation = transform.rotation.eulerAngles;

        if (dirx < 0 && diry == 0)
        {
            scale.x = scale.x * -1;
            scale.y = scale.y * -1;
        }

        transform.localScale = scale;
        transform.rotation = Quaternion.Euler(rotation);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyEntity entity = other.GetComponent<EnemyEntity>();
            if (entity != null)
            {
                Debug.Log("Damage: " + damage);
                entity.TakeDamage(damage);
            }
        }
    }
}
