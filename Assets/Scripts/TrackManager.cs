using UnityEngine;
using System.Collections.Generic;

public class TrackManager : MonoBehaviour
{
    public GameObject trackPrefab;
    public Transform player;

    public int startingTracks = 8;
    public float trackLength = 30f;

    private float nextSpawnZ = 0f;

    private List<GameObject> spawnedTracks =
        new List<GameObject>();

    void Start()
    {
        for (int i = 0; i < startingTracks; i++)
        {
            SpawnTrack();
        }
    }

    void Update()
    {
        if (player == null)
            return;

        if (player.position.z > nextSpawnZ - 90f)
        {
            SpawnTrack();
        }

        DeleteOldTracks();
    }

    void SpawnTrack()
    {
        GameObject track = Instantiate(
            trackPrefab,
            new Vector3(0f, 0f, nextSpawnZ),
            Quaternion.identity
        );

        spawnedTracks.Add(track);
        nextSpawnZ += trackLength;
    }

    void DeleteOldTracks()
    {
        if (spawnedTracks.Count == 0)
            return;

        GameObject oldest = spawnedTracks[0];

        if (player.position.z >
            oldest.transform.position.z + 50f)
        {
            spawnedTracks.RemoveAt(0);
            Destroy(oldest);
        }
    }
}