using UnityEngine;

public class DollarBehavior : ProjectileBehavior
{
    public float rotationSpeed;
    public Rigidbody2D rb;
    void Start()
    {
        rotationSpeed = Random.Range(-rotationSpeed, rotationSpeed);
        rb.angularVelocity = rotationSpeed;
    }
    
}
