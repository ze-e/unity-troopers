using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class Death : MonoBehaviour
{
    public List<string> HurtTags = new();
    public int Pierce = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        var canDamage = HurtTags.Find(tag => other.CompareTag(tag));
        if (canDamage != null)
        {
            PlayerController playerController = other.gameObject.GetComponent<PlayerController>();
            if (playerController != null)
            {
                // Call a method on the player to handle the pickup
                // For example, playerController.CollectItem(this);
                Debug.Log("Item picked up by player!");
            }
            Destroy(other.gameObject); // Destroy the pickup item after collection
            Pierce--;
            if (Pierce <= 0) Destroy(gameObject);

        }
    }
}
