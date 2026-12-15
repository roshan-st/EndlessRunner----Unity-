using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    public GameObject coinPrefab;

    public float laneDistance = 2.5f;

    void Start()
    {
        SpawnCoins();
    }

    void SpawnCoins()
    {
        // Pick a random lane for the coin line
        int lane = Random.Range(0, 3);

        float x = (lane - 1) * laneDistance;

        // Spawn a row of coins
        int coinCount = Random.Range(4, 8);

        for (int i = 0; i < coinCount; i++)
        {
            float z = 3f + i * 3f;

            Vector3 pos = new Vector3(
                transform.parent.position.x + x,
                1.5f,
                transform.parent.position.z + z
            );

            Instantiate(coinPrefab, pos,
                Quaternion.identity);
        }

        // 40% chance of a second coin row
        if (Random.value < 0.4f)
        {
            int lane2 = Random.Range(0, 3);
            float x2 = (lane2 - 1) * laneDistance;

            int count2 = Random.Range(3, 6);

            for (int i = 0; i < count2; i++)
            {
                float z = 15f + i * 3f;

                Vector3 pos = new Vector3(
                    transform.parent.position.x + x2,
                    1.5f,
                    transform.parent.position.z + z
                );

                Instantiate(coinPrefab, pos,
                    Quaternion.identity);
            }
        }
    }
}