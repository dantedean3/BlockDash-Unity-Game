using UnityEngine;

public class Goal : MonoBehaviour
{
    public GameObject goalEffect;
    public AudioClip finishSound;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (goalEffect != null)
                Instantiate(goalEffect, transform.position, Quaternion.identity);

            if (finishSound != null)
                AudioSource.PlayClipAtPoint(finishSound, transform.position);

            GameManager.Instance.Win();
        }
    }
}
