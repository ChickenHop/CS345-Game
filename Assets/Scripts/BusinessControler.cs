using UnityEngine;

public class BusinessControler : WeaponsController
{
    public AudioClip clip;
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
        AudioManager.instance.PlaySound(clip,1f);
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
        cooldownDuration = cooldownDuration * 0.9f;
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
            pierce += 1;
        }

        if (WeaponLevel % 4 == 0)
        {
            amount += 2;
            scale++;
            transform.localScale = new Vector3(scale, scale, scale);
        }
        
    }
}
