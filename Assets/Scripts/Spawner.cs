using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public float SpawnInterval;
    private float _SpawnInterval;
    public List<Enemy> Spawnables = new();
    private GameObject _player;
    void Start()
    {
        _SpawnInterval = SpawnInterval;
        _player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        _SpawnInterval -= Time.deltaTime;
        if(_SpawnInterval <= 0)
        {
            SpawnEnemy();
            _SpawnInterval = SpawnInterval;
        }
    }
    void SpawnEnemy()
    {
        if (Spawnables.Count == 0) return;
        var spawnedEnemy = Instantiate(Spawnables[Random.Range(0, Spawnables.Count)], transform.position, Quaternion.Euler(Vector3.zero));
        spawnedEnemy.Target = _player;
    }
}
