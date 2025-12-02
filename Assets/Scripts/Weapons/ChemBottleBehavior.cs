using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class ChemBottleBehavior : ProjectileBehavior
{
    public SpriteRenderer chemBottle;
    public Collider2D spillCollider;
    public Sprite spill;
    public Rigidbody2D rb;
    public float breakDelay = 1.5f;
    public float damageTickRate = 0.5f; 
    public float rotationSpeed = 180f;
    private Coroutine damageCoroutine;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        LaunchBottle();
        StartCoroutine(breakBottle());
    }
    
    public void LaunchBottle()
    {
        if (rb == null)
        {
            Debug.LogError("Rigidbody2D component missing on the bottle projectile! Cannot launch.");
            return;
        }
        
        // 1. Calculate a random angle between 45 and 135 degrees
        float randomAngle = Random.Range(45f, 135f);
        
        // 2. Convert the angle to a Vector2 direction
        float angleRadians = randomAngle * Mathf.Deg2Rad;
        Vector2 launchDirection = new Vector2(Mathf.Cos(angleRadians), Mathf.Sin(angleRadians));

        // 3. Apply the force to the Rigidbody
        // This sets the bottle on its ballistic trajectory
        rb.AddForce(launchDirection * speed, ForceMode2D.Impulse);
        rb.angularVelocity = rotationSpeed;
    }

    private IEnumerator breakBottle()
    {
        yield return new WaitForSeconds(breakDelay);
        
        Debug.Log("Bottle breaking! Activating AoE effect.");

        // 1. Stop the bottle's movement immediately upon breaking
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Static;

        
        if (chemBottle != null && spill != null)
        {
            chemBottle.sprite = spill;
        }
        
        if (spillCollider != null)
        {
            spillCollider.enabled = true;
        }

        Destroy(gameObject, destroyAfterSeconds);
        AudioManager.instance.PlaySound(clip, 1);
    }
    

    protected override void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyEntity entity = other.GetComponent<EnemyEntity>();
            if (entity != null)
            {
                Debug.Log("Damage: " + damage);
                entity.TakeDamage(damage);
            }
            // Only start the coroutine if it's not already running
            if (damageCoroutine == null)
            {
                if (entity != null)
                {
                    // Pass the target entity and start the timed damage sequence
                    damageCoroutine = StartCoroutine(DealDamageOverTime(entity));
                }
            }
        }
    }
    
    // --- NEW: Stop DoT when the enemy leaves the spill ---
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            // Stop the coroutine so the damage stops immediately
            if (damageCoroutine != null)
            {
                StopCoroutine(damageCoroutine);
                damageCoroutine = null; // Reset the reference
            }
        }
    }
    
    IEnumerator DealDamageOverTime(EnemyEntity target)
    {
        // Infinite loop while the enemy remains in the trigger zone
        while (true)
        {
            // 1. Pause execution for the specified time (0.5 seconds)
            yield return new WaitForSeconds(damageTickRate);
            
            // 2. Check if the target is still valid (hasn't been destroyed)
            if (target == null)
            {
                // Target gone, exit the loop and stop the coroutine
                damageCoroutine = null;
                yield break; 
            }

            // 3. Apply the damage
            Debug.Log("DoT Damage Tick: " + damage);
            target.TakeDamage(damage);
        }
    }
}
