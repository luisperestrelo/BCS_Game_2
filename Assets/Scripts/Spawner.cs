using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject[] _obstaclePrefabs;
    [SerializeField] private int _minimumDistanceBetweenObstacles;
    [SerializeField] private float _distanceVariation = 1.2f;
    [SerializeField] private GameObject _obstacleParent;
    
    void Start()
    {
        float testTime = Time.realtimeSinceStartup;
        SpawnRandomObstacles();
        Debug.Log("Time to spawn obstacles: " + (Time.realtimeSinceStartup - testTime));
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //This should have been in Update as to not risk a risky While, just spawn every frame until done
    private int SpawnRandomObstacles() //returns number of obstacles spawned
    {
        int obstaclesSpawned = 0;
        Vector2 spawnPosition = transform.position;
        RaycastHit2D hit = Physics2D.Raycast(transform.position, -Vector2.up); //check if there is "ground below us" - 
                                                                          //if not, means we reached the end of the map
        spawnPosition.y = hit.point.y;

        int safetyCounter = 0;
        while (hit) // while we hit something below us
        {
            if (hit.collider == null || safetyCounter > 1000) return obstaclesSpawned;

            GameObject prefabToSpawn = _obstaclePrefabs[Random.Range(0, _obstaclePrefabs.Length)];
            GameObject obstacle = Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity, _obstacleParent.transform);
            Debug.Log($"Spawning {prefabToSpawn.name} at position {spawnPosition}");

            //we also need to be careful that the raycast does not hit the object it just spawned
            //could be avoided with the physics matrix, but here I just put a big minimumDistance
            //spawnPosition.x = spawnPosition.x + _minimumDistanceBetweenObstacles + Random.Range(0, _distanceVariation);

            float newX = transform.position.x + _minimumDistanceBetweenObstacles + Random.Range(0, _distanceVariation);
            transform.position = new Vector2(newX, transform.position.y);
            spawnPosition.x = transform.position.x;
            hit = Physics2D.Raycast(transform.position, -Vector2.up);
            spawnPosition.y = hit.point.y;
            safetyCounter++; // wouldn't work for an infinite runner, but I can deal with that later
            /*
             Not gonna waste time, but I think if it were an infinite runner, I could apply a similar logic but generate in "chunks".
             Game loads -> Spawner does its things, and instead of "moving forward until the map ends" it would move forward
             until a preset distance. Then whenever the player would be within a defined distance from the Spawner, it would generate the
             next chunk.
             */

            Debug.Log(safetyCounter);
        }



        return obstaclesSpawned;
    }

}
