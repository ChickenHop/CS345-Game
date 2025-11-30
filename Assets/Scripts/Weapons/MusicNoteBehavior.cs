using UnityEngine;

public class MusicNoteBehavior : ProjectileBehavior
{
    public float moveSpeed = 5f;
    public float amplitude = 0.5f;
    public float frequency = 5f;

    private Vector3 shootDirection;
    private Vector3 perpendicularDirection;
    private float time;

    void Initialize(Vector3 direction)
    {
        // Normalize shooting direction
        shootDirection = direction.normalized;

        // Get a perpendicular vector for oscillation
        perpendicularDirection = new Vector3(-shootDirection.y, shootDirection.x, 0);
    }

    void Update()
    {
        time += Time.deltaTime;

        // Forward motion
        Vector3 forwardMove = shootDirection * moveSpeed * Time.deltaTime;

        // Sine wave offset
        float sineOffset = Mathf.Sin(time * frequency) * amplitude;
        Vector3 waveMove = perpendicularDirection * sineOffset;

        transform.position += forwardMove + waveMove * Time.deltaTime;
    }
}
