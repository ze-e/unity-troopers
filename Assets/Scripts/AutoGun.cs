using System.Collections;
using UnityEngine;

public class AutoGun : Gun
{

    private float _lastAttack = 0;

    [Min(0f)]
    [Tooltip("Time in seconds between trigger pulls.")]
    public float AttackSpeed = 1f;

    // Update is called once per frame
    void Update()
    {

        _lastAttack -= Time.deltaTime;

        if (_lastAttack <= 0)
        {
            StartCoroutine(Fire());
            _lastAttack = AttackSpeed;
        }

    }



}