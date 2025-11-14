using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject spawn;
    public Transform spawnPoint;
    public float spawnInterval = 5;

    private void Start()
    {
        InvokeRepeating("SpawnBus", spawnInterval, spawnInterval);
    }

    void SpawnBus()
    {
        Instantiate(spawn, spawnPoint.position, spawnPoint.rotation);
    }
}
