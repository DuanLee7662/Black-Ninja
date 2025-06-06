using UnityEngine;

public class ObjectPoolingManager : MonoBehaviour
{
    public static ObjectPoolingManager Instance;

    [Header("Map Pool Settings")]
    [SerializeField] private GameObject[] mapPrefabs;
    [SerializeField] private int mapPoolSize = 7;
    private ObjectPool mapPool;

    [Header("Coin Pool Settings")]
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private int coinPoolSize = 20;
    private ObjectPool coinPool;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        InitializePools();
    }

    void InitializePools()
    {
        // Tạo và khởi tạo Map Pool
        GameObject mapPoolObj = new GameObject("MapPool");
        mapPoolObj.transform.SetParent(transform);
        mapPool = mapPoolObj.AddComponent<ObjectPool>();
        mapPool.InitializePool(mapPrefabs[0], mapPoolSize, transform); // Truyền "Object Pooling" làm parent

        // Tạo và khởi tạo Coin Pool
        GameObject coinPoolObj = new GameObject("CoinPool");
        coinPoolObj.transform.SetParent(transform);
        coinPool = coinPoolObj.AddComponent<ObjectPool>();
        coinPool.InitializePool(coinPrefab, coinPoolSize, transform); // Truyền "Object Pooling" làm parent
    }

    public ObjectPool GetMapPool() => mapPool;
    public ObjectPool GetCoinPool() => coinPool;
    public GameObject[] GetMapPrefabs() => mapPrefabs;
}