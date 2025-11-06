using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class EnemyEntity : Entity
{
    Vector3 targetPosition;
    private enum State { Roam, Chase};
    [SerializeField] private float chaseDist, roamDist, shootDist;
    OutOfBounds outOfBounds;

    [SerializeField] public float attackCooldown = 1.0f;
    [SerializeField] public int attackDamage = 1;       
    private float lastAttackTime = -Mathf.Infinity;    

    State currentState;
    protected override void CustomStart()
    {
        outOfBounds = GetComponent<OutOfBounds>();
        currentState = State.Roam;
        targetPosition = (Vector2)transform.position
       + new Vector2(Random.Range(-roamDist, roamDist), Random.Range(-roamDist, roamDist));
    }
    void Update()
    {
        if (currentState == State.Roam){
            if (outOfBounds.getDistance(transform.position, targetPosition) < 1f)
            {
                targetPosition = (Vector2)transform.position + new
               Vector2(Random.Range(-roamDist, roamDist), Random.Range(-roamDist, roamDist));
            }
            if (outOfBounds.getDistance(transform.position, PlayerEntity.Instance.transform.position) < chaseDist)
            {
                currentState = State.Chase;
            }
        }else if (currentState == State.Chase)
        {
            targetPosition = PlayerEntity.Instance.transform.position;
            if (outOfBounds.getDistance(transform.position, PlayerEntity.Instance.transform.position) > chaseDist * 1.2f)
            {
                currentState = State.Roam;
            }
        }
        else
        {
            targetPosition = PlayerEntity.Instance.transform.position;
            if (outOfBounds.getDistance(transform.position, PlayerEntity.Instance.transform.position) > shootDist)
            {
                currentState = State.Chase;
            }
            
        }
        targetPosition = outOfBounds.getCoords(targetPosition);
        moveDirection = -outOfBounds.getDirection(transform.position, targetPosition).normalized;
    }
    protected override void Move()
    {
        if (moveDirection.magnitude > 0) {
            rigidBody.linearVelocity = moveDirection * moveSpeed;
        }
        else
        {
            rigidBody.linearVelocity -= rigidBody.linearVelocity * friction;
        }
        transform.up += ((Vector3)moveDirection - transform.up) / 5;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            TryAttackPlayer(collision.collider.GetComponent<PlayerEntity>());
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            TryAttackPlayer(collision.collider.GetComponent<PlayerEntity>());
        }
    }

    private void TryAttackPlayer(PlayerEntity player)
    {
        if (player != null && Time.time - lastAttackTime >= attackCooldown)
        {
            player.TakeDamage(attackDamage);
            lastAttackTime = Time.time;
        }
    }
    protected override void Die()
    {
        EnemyDrop drop = GetComponent<EnemyDrop>();
        if (drop != null) drop.TryDropItem();
        Destroy(gameObject);
    }

}