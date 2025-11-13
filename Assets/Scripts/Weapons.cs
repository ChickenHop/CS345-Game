using System.Collections;
using UnityEngine;

public abstract class Weapons : MonoBehaviour
{
    public GameObject weapon;
    public float damage;
    public float duration;
    public float speed;
    public float cooldown;
    private bool canShoot;
    public float knockback;
    private AudioSource audioSource;
    public AudioClip audioClip;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
    }
    
    // IEnumerator Shoot()
    // {
    //     // RaycastHit hit;
    //     // IDamagable target = hit.transform.GetComponent<IDamagable>();
    //     // if(target != null){
    //     //     target.TakeDamage(damage);
    //     // }
    //     canShoot = false;
    //     //yield return new WaitForSeconds(fireCooldown);
    //     canShoot = true;
    //     audioSource.PlayOneShot(audioClip, 0.2f);
    // }
}