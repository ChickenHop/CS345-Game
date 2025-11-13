using UnityEngine;

public class EnemyDrop : MonoBehaviour
{
    [SerializeField] private GameObject[] possibleDrops;
    [SerializeField] private float dropChance = 0.3f;
    [SerializeField] private GameObject expOrbPrefab; // Add this!

    [SerializeField] private int expOrbsToDrop = 1; // optional

    public void TryDropItem()
    {
        // Normal item drop
        if (Random.value <= dropChance && possibleDrops.Length > 0)
        {
            int index = Random.Range(0, possibleDrops.Length);
            Instantiate(possibleDrops[index], transform.position, Quaternion.identity);
        }

        // Always drop XP orbs
        for (int i = 0; i < expOrbsToDrop; i++)
        {
            Vector3 offset = new Vector3(Random.Range(-0.3f, 0.3f), Random.Range(-0.3f, 0.3f), 0);
            Instantiate(expOrbPrefab, transform.position + offset, Quaternion.identity);
        }
    }
}
