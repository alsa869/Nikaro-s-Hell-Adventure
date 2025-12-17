using UnityEngine;

public class Collectible : MonoBehaviour
{
public AudioClip collectSound; 

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // 1. Reproduce el sonido en la posición de la gema
            if (collectSound != null)
            {
                AudioSource.PlayClipAtPoint(collectSound, transform.position);
            }

            Destroy(gameObject);
        }
    }
}
