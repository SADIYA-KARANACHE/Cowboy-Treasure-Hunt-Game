using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    public int coinValue = 1;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Find the ScoreManager script in the scene
            ScoreManager sm = Object.FindFirstObjectByType<ScoreManager>();

            if (sm != null)
            {
                sm.AddScore(coinValue);
            }

            Destroy(gameObject);
        }
    }
}