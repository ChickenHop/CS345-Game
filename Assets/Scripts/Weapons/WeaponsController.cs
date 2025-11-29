using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Timeline;

public abstract class WeaponsController : MonoBehaviour
{
    public GameObject prefab;
    public int damage;
    public float speed;
    public float cooldownDuration;
    private float currentCooldown;
    public int pierce;
    public String description;
    public int amount;
    [SerializeField] protected bool attacking = false;
    public float scale;
    public float delayBetweenSpawns;
    private AudioSource audioSource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        currentCooldown = cooldownDuration;
        audioSource = GetComponent<AudioSource>();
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
    
    protected virtual void Attack()
    {
        attacking = true;
        Debug.Log("attacking " + attacking);
        currentCooldown = cooldownDuration;
        audioSource.Play();
    }

    protected IEnumerator delay(float i)
    {
        WaitForSeconds delay = new WaitForSeconds(i);
        yield return delay;
    }
}