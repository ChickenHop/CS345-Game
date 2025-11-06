using System.Collections;
using UnityEngine;

public abstract class Weapons : MonoBehaviour
{
    public GameObject weapon;
    public float damage;
    public float duration;
    public float speed;
    public float cooldown;
    float currentCooldown;
    public float knockback;

    void Start()
    {
        currentCooldown = cooldown;
    }
    
    protected IEnumerator startCountdown(){
        yield return new WaitForSeconds(duration);
        Destroy(this.gameObject);
    }
}
