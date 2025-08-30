using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float Speed = 1;
    public float LifeTime = 1;
    private float _Direction = 1;

    public List<string> CantPass = new();

    private void Awake()
    {
        if (transform.parent != null)
        {
            if (transform.parent.CompareTag("Player"))
            {
                CantPass.Add("Enemy");
            }
            else if (transform.parent.CompareTag("Enemy"))
            {
                CantPass.Add("Player");
            }
        }
    }
    void Update()
    {
        transform.position += transform.right * Speed * Time.deltaTime * _Direction;
        LifeTime -= Time.deltaTime;

        if(LifeTime <= 0)
        {
            Destroy(gameObject);
        }
    }

    internal void SetDirection(float x)
    {
        _Direction = -x;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var canDamage = CantPass.Find(tag => other.CompareTag(tag));
        if (canDamage != null)
        {
            Destroy(gameObject);
        }
    }
}
