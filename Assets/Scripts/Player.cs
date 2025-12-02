using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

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
    private float regenTimer = 0f;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }
    public void HealPercent(float percent)
    {
        float healAmount = defaultHealth * percent;
        int intHeal = Mathf.RoundToInt(healAmount);

        health = Mathf.Min(health + intHeal, Mathf.RoundToInt(defaultHealth));
        UpdateHealthBar();
    }
    protected override void CustomStart()
    {
        defaultHealth = health;

    }
    public void IncreaseMaxHealth(float multiplier)
    {
        int newMax = Mathf.RoundToInt(defaultHealth * multiplier);
        int delta = newMax - health;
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
        regenTimer += Time.deltaTime;

        if (regenTimer >= 1f)
        {
            regenTimer = 0f;

            int regenAmount = Mathf.RoundToInt(defaultHealth * 0.01f);
            health = Mathf.Min(health + regenAmount, Mathf.RoundToInt(defaultHealth));
            UpdateHealthBar();
        }
        ;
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
