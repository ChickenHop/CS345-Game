using UnityEngine;
using UnityEngine.UI;

public class PlayerEntity : Entity
{
    private float defaultHealth;
    public static PlayerEntity Instance;
    public Animator animator;
    [SerializeField] public float attackCooldown = 1.0f;
    [SerializeField] public int attackDamage = 1;
    [SerializeField] public SpriteRenderer sprite;
    private float lastAttackTime = -Mathf.Infinity;
    [SerializeField] private Image healthBar;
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
            if (moveDirection.x > 0)
            {
                sprite.flipX = false; // Face right (original orientation)
            }
            else if (moveDirection.x < 0)
            {
                sprite.flipX = true; // Face left (flipped)
            }
            animator.SetTrigger("run");
            rigidBody.linearVelocity = moveDirection * moveSpeed;
        }
        else
        {
            animator.SetTrigger("idle");
            rigidBody.linearVelocity -= rigidBody.linearVelocity * friction;
        }
    }
    void Update()
    {
        moveDirection = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical")).normalized;
    }

    public void UpdateHealthBar()
    {
        healthBar.fillAmount = health / defaultHealth;
    }
    public override void TakeDamage(int amount)
    {
        health -= amount;

        if (!isFlashing)
            StartCoroutine(FlashRed());

        if (health <= 0)
        {
            Die();
            GameManager.instance.Lose();
        }
    }
    
}
