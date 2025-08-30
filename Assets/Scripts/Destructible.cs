using System.Collections.Generic;
using UnityEngine;

public class Destructible : MonoBehaviour
{
    public float Health { get; private set; } = 100f; // Default health value
    public float MaxHealth { get; private set; } = 100f;

    public bool IsDead {  get => Health <= 0; }

    private void Start()
    {
        Health = MaxHealth;
    }

    public void SetMaxHealth(float value) {
        MaxHealth = value;
    }

    public void SetHealth(float value)
    {
        Health = value;
    }

    public void ApplyDamage(float damage)
    {
        Health -= damage;

        if(Health > MaxHealth)
        {
            Health = MaxHealth; // Ensure health does not exceed max health
        }

        if (IsDead)
        {
            Destroy(gameObject); // Destroy the object when health reaches zero
        }
    }
}
