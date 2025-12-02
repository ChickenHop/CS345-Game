using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Timeline;

public abstract class WeaponsController : MonoBehaviour
{
    public GameObject prefab;
    public int damage; //how much damage weapon does
    public float speed;
    public float cooldownDuration; //how long between attacks
    private float currentCooldown;
    public int pierce; //how many enemes weapon can hit before being destorey
    public String description;
    public string name;
    public Sprite icon;
    public int amount; // how many objects are spawned
    [SerializeField] protected bool attacking = false;
    public float scale; //how big weapon is
    public float delayBetweenSpawns;
    protected int WeaponLevel=1;
    public int damageUP; //how much damage added on level up
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        currentCooldown = cooldownDuration;
    }
    public void StartSpawning()
    {
        StartCoroutine(SpawnWithDelay());
    }
    protected IEnumerator SpawnWithDelay()
    {
        for (int i = 0; i < amount; i++)
        {
            SpawnObject();
            yield return new WaitForSeconds(delayBetweenSpawns);
        }
    }
    
    protected virtual void SpawnObject()
    {
        GameObject spawnedObj = Instantiate(prefab, transform.position, transform.rotation);
        spawnedObj.GetComponent<ProjectileBehavior>().Initialize(damage,pierce,speed,scale);
    }

    // Update is called once per frame
    protected void FixedUpdate()
    {
        if (!attacking)
        {
            currentCooldown -= Time.deltaTime;
            Debug.Log("reducing cooldown " + currentCooldown);
        }
        if (currentCooldown <= 0f)
        {
            Attack();
        }
    }

    [ContextMenu("LevelUp")]
    public virtual void LevelUpWeapon()
    {
        Debug.Log("Level up");
        WeaponLevel++;
    }

    public virtual void BecomeMajor()
    {
        Debug.Log("BecomeMajor");
        GameManager.instance.fristWeapon=false;
    }
    
    
    protected virtual void Attack()
    {
        attacking = true;
        Debug.Log("attacking " + attacking);
        currentCooldown = cooldownDuration;
    }

    protected IEnumerator delay(float i)
    {
        WaitForSeconds delay = new WaitForSeconds(i);
        yield return delay;
    }
}
