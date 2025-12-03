using UnityEngine;

public class ChemBottleController : WeaponsController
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
        amount = (amount * 2);
        scale++;
        transform.localScale = new Vector3(scale, scale, scale);
        cooldownDuration = cooldownDuration * 0.75f;
    }
    public override void LevelUpWeapon()
    {
        base.LevelUpWeapon();
        damage += damageUP;
        scale += .1f;
        transform.localScale = new Vector3(scale, scale, scale);
        if (WeaponLevel % 2 == 0)
        {
            cooldownDuration = cooldownDuration * 0.9f;
        }

        if (WeaponLevel % 3 == 0)
        {
            scale++;
            transform.localScale = new Vector3(scale, scale, scale);
        }

        if (WeaponLevel % 4 == 0)
        {
            amount++;
        }
        
    }
}
