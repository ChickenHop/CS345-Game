using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class EnemyEntity : Entity
{
    Vector3 targetPosition;
    
  
    [SerializeField] public float attackCooldown = 0.5f;
    [SerializeField] public int attackDamage = 1;       
    private float lastAttackTime = -Mathf.Infinity;    
    [SerializeField] private Animator animator;
    [SerializeField] private Collider2D coll;
    public bool tagged = false;

    protected override void CustomStart()
    {
       
    }
    void Update()
    {
    }

    protected override void Move()
    {
        Vector2 direction = (PlayerEntity.Instance.transform.position - transform.position).normalized;

        rigidBody.MovePosition(
            rigidBody.position + direction * moveSpeed * Time.fixedDeltaTime
        );
    }


    // private void OnCollisionEnter2D(Collision2D collision)
    // {
    //     if (collision.collider.CompareTag("Player"))
    //     {
    //         TryAttackPlayer(collision.collider.GetComponent<PlayerEntity>());
    //     }
    // }
    //
    // private void OnCollisionStay2D(Collision2D collision)
    // {
    //     if (collision.collider.CompareTag("Player"))
    //     {
    //         TryAttackPlayer(collision.collider.GetComponent<PlayerEntity>());
    //     }
    // }
    
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            TryAttackPlayer(collision.GetComponent<PlayerEntity>());
        }
    }

    void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            TryAttackPlayer(collision.GetComponent<PlayerEntity>());
        }
    }
    

    private void TryAttackPlayer(PlayerEntity player)
    {
        if (player != null && Time.time - lastAttackTime >= attackCooldown)
        {
            player.TakeDamage(attackDamage);
            player.UpdateHealthBar();
            lastAttackTime = Time.time;
        }
    }
    protected override void Die()
    {
        coll.enabled = false;
        
        animator.SetTrigger("die");
    }
    
    //This Function is called after the death animation is played
    public void OnEnemyDeath()
    {
        EnemyDrop drop = GetComponent<EnemyDrop>();
        if (drop != null) drop.TryDropItem();
        Destroy(gameObject);
    }

}