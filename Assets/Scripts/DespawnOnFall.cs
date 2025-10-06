using UnityEngine;

public class DespawnOnFall : MonoBehaviour
{
    public float yThreshold = -10f;

    void Update()
    {
        if (transform.position.y < yThreshold)
        {
            Debug.Log("Player fell out of bounds!");
            Destroy(gameObject);
        }
    }
}
