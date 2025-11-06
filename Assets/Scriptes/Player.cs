using UnityEngine;
public class PlayerEntity : Entity
{
    private float defaultHealth;
    public static PlayerEntity Instance;
    public Animator animator;
    [SerializeField] public float attackCooldown = 1.0f;
    [SerializeField] public int attackDamage = 1;
    private float lastAttackTime = -Mathf.Infinity;
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }
   
    protected override void CustomStart()
    {
        defaultHealth = health;

    }
    public void IncreaseMaxHealth(float multiplier)
    {
        int newMax = Mathf.RoundToInt(defaultHealth * multiplier);
        int delta = newMax - health;
        health += delta;        // optional: heal the increase immediately
        defaultHealth = newMax; // update the max
        Debug.Log($"Health increased: new health = {health}");
    }

    protected override void Move()
    {
        if (moveDirection.magnitude > 0)
        {
            rigidBody.linearVelocity = moveDirection * moveSpeed;
        }
        else
        {
            rigidBody.linearVelocity -= rigidBody.linearVelocity * friction;
        }
    }
    void Update()
    {
        moveDirection = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical")).normalized;
        }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Enemy"))
        {
            TryAttackPlayer(collision.collider.GetComponent<EnemyEntity>());
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Enemy"))
        {
            TryAttackPlayer(collision.collider.GetComponent<EnemyEntity>());
        }
    }

    private void TryAttackPlayer(EnemyEntity Enemy)
    {
        if (Enemy != null && Time.time - lastAttackTime >= attackCooldown)
        {
            Enemy.TakeDamage(attackDamage);
            lastAttackTime = Time.time;
        }
    }
}
