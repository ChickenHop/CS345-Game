using System.Collections;
using UnityEngine;

public class BookController : WeaponsController
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
    }
    
    protected override void Attack()
    {
        base.Attack();
        StartSpawning();
        attacking = false;
        Debug.Log("attacking finished " + attacking);
    }
}
