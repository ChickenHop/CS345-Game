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
    public override void BecomeMajor()
    {
        base.BecomeMajor();
        damage = (int)(damage * 1.5);
        pierce = (pierce * 2);
        amount = (amount * 2);
        scale++;
        transform.localScale = new Vector3(scale, scale, scale);
        cooldownDuration = cooldownDuration * 0.75f;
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
            pierce += 3;
            scale++;
            transform.localScale = new Vector3(scale, scale, scale);
        }

        if (WeaponLevel % 4 == 0)
        {
            amount++;
        }
        
    }
}
