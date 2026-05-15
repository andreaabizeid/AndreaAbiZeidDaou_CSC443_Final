using System.Collections.Generic;
using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [Header("Coin")]
    [SerializeField] private GameObject coinPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private int minAmount = 4;
    [SerializeField] private int maxAmount = 7;
    [SerializeField] private float spawnChance = 0.75f;

    [Header("Position")]
    [SerializeField] private float laneOffset = 2f;
    [SerializeField] private float coinHeight = 1f;
    [SerializeField] private float spacing = 1.5f;

    [Header("Obstacle Check")]
    [SerializeField] private Vector3 checkSize = new Vector3(1.2f, 2f, 1.2f);
    [SerializeField] private int maxAttempts = 15;

    private Chunk chunk;
    private List<GameObject> coins = new();

    void Awake()
    {
        chunk = GetComponent<Chunk>();
    }

    void OnEnable()
    {
        SpawnCoins();
    }

    void OnDisable()
    {
        RemoveCoins();
    }

    private void SpawnCoins()
    {
        RemoveCoins();

        if (coinPrefab == null || chunk == null)
            return;

        if (Random.value > spawnChance)
            return;

        int amount = Random.Range(minAmount, maxAmount + 1);

        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            int lane = Random.Range(-1, 2);

            float startZ = Random.Range(
                -chunk.Length * 0.4f,
                 chunk.Length * 0.4f
            );

            if (LineIsBlocked(lane, startZ, amount))
                continue;

            CreateCoinLine(lane, startZ, amount);
            return;
        }
    }

    private bool LineIsBlocked(int lane, float startZ, int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            Vector3 localPos = new Vector3(
                lane * laneOffset,
                coinHeight,
                startZ + (i * spacing)
            );

            Vector3 worldPos = transform.TransformPoint(localPos);

            Collider[] hits = Physics.OverlapBox(
                worldPos,
                checkSize * 0.5f,
                Quaternion.identity
            );

            foreach (Collider hit in hits)
            {
                if (hit.CompareTag("Obstacle"))
                    return true;
            }
        }

        return false;
    }

    private void CreateCoinLine(int lane, float startZ, int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            Vector3 localPos = new Vector3(
                lane * laneOffset,
                coinHeight,
                startZ + (i * spacing)
            );

            GameObject newCoin = Instantiate(coinPrefab, transform);
            newCoin.transform.localPosition = localPos;
            newCoin.transform.localRotation = coinPrefab.transform.localRotation;

            coins.Add(newCoin);
        }
    }

    private void RemoveCoins()
    {
        for (int i = 0; i < coins.Count; i++)
        {
            if (coins[i] != null)
                Destroy(coins[i]);
        }

        coins.Clear();
    }
}