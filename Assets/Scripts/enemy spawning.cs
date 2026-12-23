using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.InputSystem.Controls;

public class Spawning : MonoBehaviour
{
    public GameObject spawned;
    public int spawn_radius = 10;
    public int maxEnemies;
 

    void Start()
    {
        //spawns enemies the num of max enemies
        for(int i = 0; i < maxEnemies; i++)
        {
            spawn();
        }
    }

    void spawn()
    {
        //randomly spawing enemies
        Vector3 randomDirection = Random.insideUnitSphere * spawn_radius;
        

        Vector3 spawnPosition = transform.position + randomDirection;

        spawnPosition.y = 1;
        Instantiate(spawned, spawnPosition, Quaternion.identity);
    }
}
