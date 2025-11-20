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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        currentCooldown = cooldownDuration;
    }
    protected void SpawnObject()
    {
        GameObject spawnedObj = Instantiate(prefab, transform.position, transform.rotation);
        spawnedObj.GetComponent<ProjectileBehavior>().Initialize(damage);
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        currentCooldown -= Time.deltaTime;
        if (currentCooldown <= 0f)
        {
            Attack();
        }
    }
    
    protected virtual void Attack()
    {
        currentCooldown = cooldownDuration;
    }
}