using UnityEngine;

public class Pickup : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            PlayerController playerController = other.gameObject.GetComponent<PlayerController>();
            if (playerController != null)
            {
                // Call a method on the player to handle the pickup
                // For example, playerController.CollectItem(this);
                Debug.Log("Item picked up by player!");
            }
            Destroy(gameObject); // Destroy the pickup item after collection
        }
    }
}
