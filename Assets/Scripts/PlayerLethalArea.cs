using UnityEngine;

public class PlayerLethalArea : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerHealth plyrHealth = collision.GetComponent<PlayerHealth>();
        plyrHealth.AddDamager();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        PlayerHealth plyrHealth = collision.GetComponent<PlayerHealth>();
        plyrHealth.RemoveDamager();
    }
}
