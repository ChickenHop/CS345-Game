using UnityEngine;
public class PlayerEntity : Entity
{
    private float defaultHealth;
    public static PlayerEntity Instance;
    public Animator animator;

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
    
}
