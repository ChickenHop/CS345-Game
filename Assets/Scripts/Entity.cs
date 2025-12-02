using UnityEngine;
using System.Collections;

public abstract class Entity : MonoBehaviour
{
    protected Rigidbody2D rigidBody;
    protected SpriteRenderer spriteRenderer;
    public int health;

    [SerializeField] protected float friction;
    [SerializeField] public float moveSpeed;

    protected Vector2 moveDirection;
    public string opponentTag;

    [SerializeField] private float flashDuration = 0.1f;
    protected bool isFlashing = false;
    private Color originalColor;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rigidBody = GetComponent<Rigidbody2D>();
        originalColor = spriteRenderer.color;
        CustomStart();
    }

    abstract protected void CustomStart();
    abstract protected void Move();
    void FixedUpdate() { Move(); }

    public virtual void TakeDamage(int amount)
    {
        health -= amount;

        if (!isFlashing)
            StartCoroutine(FlashRed());

        if (health <= 0)
        {
            Die();
        }
    }

    protected IEnumerator FlashRed()
    {
        isFlashing = true;
        spriteRenderer.color = Color.red;

        yield return new WaitForSeconds(flashDuration);

        spriteRenderer.color = originalColor;
        isFlashing = false;
    }

    protected virtual void Die()
    {
        Destroy(gameObject);
    }
}
