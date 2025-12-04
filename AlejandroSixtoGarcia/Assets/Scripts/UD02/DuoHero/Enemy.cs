using UnityEngine;

public class Enemy : MonoBehaviour
{
    private void OnTriggerEnter(Collider infoCollider)
    {
        if (infoCollider.CompareTag("Sword"))
        {
            Destroy(gameObject);
        }
    }
}
