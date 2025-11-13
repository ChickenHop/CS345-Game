using UnityEngine;

public class ExpOrb : MonoBehaviour
{
    [SerializeField] private float xpValue = 10f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerExperience.Instance.AddExperience(xpValue);
            Destroy(gameObject);
        }
    }
}
