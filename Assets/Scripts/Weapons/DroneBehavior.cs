using UnityEngine;

public class DroneBehavior : ProjectileBehavior
{
    private const string EnemyTag = "Enemy";
    private Transform targetEnemy;
    private Vector3 movementDirection;
    
    protected override void Start()
    {
        base.Start();
        
        FindNearestEnemyTarget();
        
        if (targetEnemy != null)
        {
            Vector3 targetPosition = targetEnemy.position;
            movementDirection = (targetPosition - transform.position).normalized;
        }
        else
        {
            Debug.Log("No enemy target found. Destroying projectile immediately.");
            Destroy(gameObject); 
        }
    }

    // Update is called once per frame and handles movement
    void Update()
    {
        if (targetEnemy != null)
        {
     
            movementDirection = (targetEnemy.position - transform.position).normalized;
        
            float angle = Mathf.Atan2(movementDirection.y, movementDirection.x);
            transform.rotation = Quaternion.Euler(0f, 0f, angle * Mathf.Rad2Deg);
            
            transform.position += movementDirection * speed * Time.deltaTime;
        }
        else
        {
            FindNearestEnemyTarget();
        }
        
    }
    
    private void FindNearestEnemyTarget()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag(EnemyTag);

        if (enemies.Length == 0)
        {
            Debug.Log("Projectile spawned but found no target.");
            return;
        }

        float shortestDistance = Mathf.Infinity;
        Transform nearestEnemyTransform = null;
        Vector3 currentPosition = transform.position;
        
        foreach (GameObject enemy in enemies)
        {
            float distanceToEnemy = Vector3.Distance(currentPosition, enemy.transform.position);
            EnemyEntity enemyScript = enemy.GetComponent<EnemyEntity>();

            if (distanceToEnemy < shortestDistance && !enemyScript.tagged)
            {
                shortestDistance = distanceToEnemy;
                nearestEnemyTransform = enemy.transform;
            }
        }
        
        targetEnemy = nearestEnemyTransform;
        EnemyEntity enemyEntity = targetEnemy.GetComponent<EnemyEntity>();
        enemyEntity.tagged = true;
    }
}
