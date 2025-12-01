using System.Collections;
using UnityEngine;

public class StinkBehavior : MonoBehaviour
{
    public int damage;
    private Coroutine damageCoroutine;
    public float damageTickRate = 0.5f;
    public Vector3 rotationSpeed = new Vector3(0, 0, 0);
    public float scale = 1.5f;
    
    public Sprite icon;
    public string name;
    public string description;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.transform.localScale = new Vector3(scale, scale, scale);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }

    public void UpdateScale(float num)
    {
        this.scale = num;
        transform.localScale = new Vector3(scale, scale, scale);
    }
    
    protected void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            // Only start the coroutine if it's not already running
            if (damageCoroutine == null)
            {
                EnemyEntity entity = other.GetComponent<EnemyEntity>();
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
