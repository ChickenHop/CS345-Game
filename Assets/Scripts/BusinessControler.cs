using UnityEngine;

public class BusinessControler : WeaponsController
{
    protected override void Start()
    {
        base.Start();
    }

    protected override void SpawnObject()
    {
        float horizontal = Random.Range(-7, 7) + PlayerEntity.Instance.transform.position.x;
        Vector2 spawnPos = new Vector2(horizontal, transform.position.y+6);
        GameObject spawnedObj = Instantiate(prefab, spawnPos, transform.rotation);
        spawnedObj.GetComponent<ProjectileBehavior>().Initialize(damage,pierce,speed,scale);
    }
    

    protected override void Attack()
    {
        base.Attack();
        StartSpawning();
        attacking = false;
        Debug.Log("attacking finished " + attacking);
    }
}
