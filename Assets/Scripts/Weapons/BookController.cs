using UnityEngine;

public class BookController : WeaponsController
{
    public ProjectileBehavior projectile;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
    }
    
    protected override void Attack()
    {
        base.Attack();
        SpawnObject();
    }
}
