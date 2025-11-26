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
        for (int i=0; i < amount; i++)
        {
            SpawnObject();
            delay(0.5f);
        }
        attacking = false;
        Debug.Log("attacking finished " + attacking);
    }
}
