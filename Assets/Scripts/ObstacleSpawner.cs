using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab;

    public float laneDistance = 2.5f;

    // How far into the track to start placing obstacles
    // Prevents obstacles at the very start
    public float minZ = 5f;
    public float maxZ = 25f;

    void Start()
    {
        SpawnPattern();
    }

    void SpawnPattern()
    {
        // Pick a random pattern
        int pattern = Random.Range(0, 6);

        switch (pattern)
        {
            case 0:
                // Single center
                Spawn(1, RandomZ());
                break;

            case 1:
                // Single left
                Spawn(0, RandomZ());
                break;

            case 2:
                // Single right
                Spawn(2, RandomZ());
                break;

            case 3:
                // Left and right — center lane is FREE
                Spawn(0, RandomZ());
                Spawn(2, RandomZ());
                break;

            case 4:
                // Two obstacles, different depths
                Spawn(0, RandomZ());
                Spawn(1, RandomZ() + 8f);
                break;

            case 5:
                // Staggered
                Spawn(2, RandomZ());
                Spawn(1, RandomZ() + 10f);
                break;
        }
    }

    float RandomZ()
    {
        return Random.Range(minZ, maxZ);
    }

    void Spawn(int lane, float z)
    {
        // Convert lane (0,1,2) to world X
        float x = (lane - 1) * laneDistance;

        Vector3 spawnPos = new Vector3(
            transform.parent.position.x + x,
            1.5f,
            transform.parent.position.z + z
        );

        Instantiate(
            obstaclePrefab,
            spawnPos,
            Quaternion.identity
        );
    }
}