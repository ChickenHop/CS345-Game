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
        GameObject spawnedBook = Instantiate(prefab);
        spawnedBook.transform.position = transform.position;
    }
}
