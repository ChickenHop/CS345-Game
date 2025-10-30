using UnityEngine;
using System.Collections;
public abstract class Entity : MonoBehaviour
{
    protected Rigidbody2D rigidBody;
    protected SpriteRenderer spriteRenderer;
    public int health;
    [SerializeField] protected float friction;
    [SerializeField] protected float moveSpeed;
    protected Vector2 moveDirection;
    public string opponentTag;
    
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rigidBody = GetComponent<Rigidbody2D>();
        CustomStart();
    }
    abstract protected void CustomStart();
    abstract protected void Move();
    void FixedUpdate() { Move(); }
}
