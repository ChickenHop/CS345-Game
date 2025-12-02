using UnityEngine;

public class CalculatorController : WeaponsController
{
    public GameObject[] projectilePrefabs;
    private const string EnemyTag = "Enemy";
    private Transform targetEnemy;
    public float spreadAngle = 30f;
    public AudioClip clip;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
    }
    
    private void SpawnObjects() 
    {
        // 1. Find the target position (reusing the search logic)
        Transform nearestEnemy = FindNearestEnemyTransform();
        if (nearestEnemy == null)
        {
            
            return;
        }

        // 2. Calculate the base aim direction
        Vector3 baseDirection = (nearestEnemy.position - transform.position);
        float baseAngle = Mathf.Atan2(baseDirection.y, baseDirection.x) * Mathf.Rad2Deg;

        // 3. Set up the spread logic
        float angleStep = spreadAngle / (amount - 1);
        float currentAngle = baseAngle - (spreadAngle / 2f);

       

        // 4. Loop and fire each pellet
        for (int i = 0; i < amount; i++)
        {
            // Calculate the pellet's specific direction from the spread angle
            Quaternion rotation = Quaternion.Euler(0f, 0f, currentAngle);
            Vector3 pelletDirection = rotation * Vector3.right; // Vector.right is the initial direction (1, 0, 0)

            // Instantiate the projectile (pellet)
            int randomPrefabIndex = Random.Range(0, projectilePrefabs.Length); // Choose a prefab 
            GameObject spawnedObj = Instantiate(projectilePrefabs[randomPrefabIndex], transform.position, rotation);
            
            // Get the projectile's script
            if (spawnedObj.TryGetComponent<MathBehvavior>(out MathBehvavior projectileScript))
            {
                // Initialize the stats
                projectileScript.Initialize(damage, pierce, speed, scale);
                
                // CRUCIAL: Pass the calculated direction
                projectileScript.SetDirection(pelletDirection); 
            }

            currentAngle += angleStep; // Move to the next angle in the spread
        }
        attacking = false;
    }
    protected override void Attack()
    {
        base.Attack();
        AudioManager.instance.PlaySound(clip,1f);
        SpawnObjects();
    }
    private Transform FindNearestEnemyTransform()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag(EnemyTag);
        if (enemies.Length == 0) return null;

        float shortestDistance = Mathf.Infinity;
        Transform nearestEnemyTransform = null;
        Vector3 currentPosition = transform.position;

        foreach (GameObject enemy in enemies)
        {
            float distanceToEnemy = Vector3.Distance(currentPosition, enemy.transform.position);
            if (distanceToEnemy < shortestDistance)
            {
                shortestDistance = distanceToEnemy;
                nearestEnemyTransform = enemy.transform;
            }
        }
        return nearestEnemyTransform;
    }
    public override void BecomeMajor()
    {
        base.BecomeMajor();
        damage = (int)(damage * 1.5);
        pierce = (pierce * 2);
        amount = (int)(amount * 1.5);
        cooldownDuration = cooldownDuration * 0.9f;
    }
    public override void LevelUpWeapon()
    {
        base.LevelUpWeapon();
        damage += damageUP;
        if (WeaponLevel % 2 == 0)
        {
            cooldownDuration = cooldownDuration * 0.9f;
            
        }

        if (WeaponLevel % 3 == 0)
        {
            pierce += 1;
        }

        if (WeaponLevel % 4 == 0)
        {
            amount += 2;
        }
        
    }
}
