using System.Collections.Generic;
using UnityEngine;

public class DamageApplier : MonoBehaviour
{
    public List<string> HurtTags = new();
    public float Damage = 10f; // Default damage value, can be set in the inspector

    private void OnTriggerEnter2D(Collider2D other)
    {
        var canDamage = HurtTags.Find(tag => other.CompareTag(tag));
        if (canDamage != null)
        {
           other.GetComponent<Destructible>().ApplyDamage(Damage);
        }
    }
}
