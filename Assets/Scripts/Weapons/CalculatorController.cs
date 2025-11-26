using UnityEngine;

public class CalculatorController : WeaponsController
{
    public GameObject[] projectilePrefabs;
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
