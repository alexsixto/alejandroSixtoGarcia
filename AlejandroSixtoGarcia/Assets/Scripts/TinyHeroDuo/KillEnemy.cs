using UnityEngine;

public class KillEnemy : MonoBehaviour
{
    private void OnTriggerEnter(Collider infoCollider)
    {
        if (infoCollider.CompareTag("Sword"))
        {
            Destroy(gameObject);
        }
    }
}
