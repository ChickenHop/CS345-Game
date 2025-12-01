using UnityEngine;

public class MusicNoteBehavior : ProjectileBehavior
{
    public float moveSpeed = 5f;
    public float amplitude = 0.1f;
    public float frequency = 5f;
    public float waveStrenght = 0.3f;

    private Vector3 shootDirection;
    private Vector3 perpendicularDirection;
    private float time;
    public AudioClip clip2;
    public AudioClip clip3;
    private int rand;

    void Start()
    { 
        base.Start();
        // Normalize shooting direction
        rand = Random.Range(0,100);
        if (rand <= 50)
        {
            shootDirection = transform.right;
        }
        if (rand >= 51){
            shootDirection = -transform.right;
        }

        // Get a perpendicular vector for oscillation
        perpendicularDirection = new Vector3(-shootDirection.y, shootDirection.x, 0);
        time = 0f;
    }

    void FixedUpdate()
    {
        time += Time.deltaTime;

        // Forward motion
        Vector3 forwardMove = shootDirection * moveSpeed * Time.deltaTime;

        // Sine wave offset
        float sineOffset = Mathf.Cos(time * frequency) * amplitude;
        Vector3 waveMove = perpendicularDirection * sineOffset;

        transform.position += forwardMove + waveMove * waveStrenght;
    }

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        if (enemiesHit < pierce && other.CompareTag("Enemy"))
        {
            enemiesHit++;
            EnemyEntity entity = other.GetComponent<EnemyEntity>();
            if (entity != null)
            {
                Debug.Log("Damage: " + damage);
                entity.TakeDamage(damage);

                rand = Random.Range(0,3);
                if (rand == 0)
                {
                    AudioManager.instance.PlaySound(clip, 1);
                } else if (rand == 1) {
                    AudioManager.instance.PlaySound(clip2, 1);
                } else if (rand == 2)
                {
                    AudioManager.instance.PlaySound(clip3, 1);
                }
            }
            if (enemiesHit >= pierce)
            {
                Destroy(gameObject);
            }
        }
    }
}
