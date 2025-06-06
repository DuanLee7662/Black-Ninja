using System.Collections.Generic;
using UnityEngine;

public class CoinPoolManager : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float spawnDistance = 30f;
    private ObjectPool coinPool;
    private UnlimitedMap mapManager;
    private Dictionary<GameObject, List<GameObject>> activeCoins = new Dictionary<GameObject, List<GameObject>>();

    public UnlimitedMap MapManager
    {
        get => mapManager;
        set => mapManager = value;
    }

    void Awake()
    {
        if (ObjectPoolingManager.Instance != null)
        {
            coinPool = ObjectPoolingManager.Instance.GetCoinPool();
        }
        else
        {
            Debug.LogError("ObjectPoolingManager not found!");
            return;
        }
    }

    void Update()
    {
        foreach (GameObject map in mapManager.GetSpawnedMaps())
    {
        float distance = Vector3.Distance(player.position, map.transform.position);

        // Chỉ spawn coin nếu map trong phạm vi spawnDistance
        if (distance < spawnDistance && (!activeCoins.ContainsKey(map) || activeCoins[map].Count == 0))
        {
            InitializeCoinsForMap(map);
        }
    }
    }

    public void InitializeCoinsForMap(GameObject map)
    {
        if (coinPool == null)
        {
            Debug.LogError("coinPool is null in InitializeCoinsForMap!");
            return;
        }

        CoinPositions positionsComponent = map.GetComponent<CoinPositions>();
        if (positionsComponent == null)
        {
            Debug.LogWarning("No CoinPositions component found on " + map.name + ". No coins will spawn.");
            return;
        }

        if (activeCoins.ContainsKey(map))
        {
            foreach (GameObject coin in activeCoins[map])
            {
                if (coin != null && coin.activeInHierarchy)
                {
                    coinPool.ReturnToPool(coin);
                }
            }
            activeCoins.Remove(map);
        }

        Vector3[] coinPositions = positionsComponent.GetWorldCoinPositions();
        List<GameObject> coins = new List<GameObject>();
        Debug.Log("Spawning " + coinPositions.Length + " coins for " + map.name + " at map position " + map.transform.position);
        foreach (Vector3 pos in coinPositions)
        {
            GameObject coin = coinPool.GetFromPool(pos, Quaternion.identity);
            coins.Add(coin);
        }
        activeCoins[map] = coins;
    }

    public void ReturnCoinsForMap(GameObject map)
    {
        if (activeCoins.ContainsKey(map))
        {
            foreach (GameObject coin in activeCoins[map])
            {
                if (coin != null && coin.activeInHierarchy)
                {
                    coinPool.ReturnToPool(coin);
                }
            }
            activeCoins.Remove(map);
            Debug.Log("Returned coins for " + map.name);
        }
    }
}