using UnityEngine;

public class CoinCollectionWithSound : MonoBehaviour
{
    public AudioClip coinSound;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Collect the coin only when the Player touches it.
        if (other.CompareTag("Player"))
        {
            ScoreManager.Instance.AddScore(10);

            if (coinSound != null)
            {
                AudioSource.PlayClipAtPoint(coinSound, transform.position);
            }
            else
            {
                Debug.LogWarning("Coin collection sound is not assigned.", this);
            }

            Destroy(gameObject);
        }
    }
}
