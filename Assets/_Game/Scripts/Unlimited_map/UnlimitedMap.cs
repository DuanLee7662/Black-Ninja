using System.Collections.Generic;
using UnityEngine;

public class UnlimitedMap : MonoBehaviour
{
    public Transform player;
    public float length = 20f;

    private List<GameObject> spawnedMaps = new List<GameObject>();
    private ObjectPool mapPool;
    private CoinPoolManager coinPoolManager;

    void Start()
    {
        //lấy mapPool từ ObjectPoolingManager
        if (ObjectPoolingManager.Instance != null)
        {
            mapPool = ObjectPoolingManager.Instance.GetMapPool();
        }
        else
        {
            Debug.LogError("ObjectPoolingManager not found!");
            return;
        }
        //lấy coinPoolManager từ CoinPoolManager
        coinPoolManager = GetComponent<CoinPoolManager>();
        if (coinPoolManager == null)
        {
            Debug.LogError("CoinPoolManager not found! Please attach it to this GameObject.");
            return;
        }

        coinPoolManager.MapManager = this;
        InitializeFirstMap();
    }

    void Update()
    {
        //kiểm tra xem player đã đi qua map cuối cùng chưa
        if (spawnedMaps.Count == 0)
        {
            InitializeFirstMap();
            return;
        }
        //nếu player đi qua map cuối cùng thì tạo map mới
        if (player.position.x > spawnedMaps[spawnedMaps.Count - 1].transform.position.x - length / 2)
        {
            SpawnNewMap(Vector3.right);
        }
        else if (player.position.x < spawnedMaps[0].transform.position.x + length / 2)
        {
            SpawnNewMap(Vector3.left);
        }
    }

    void InitializeFirstMap()
    {
        //tạo map đầu tiên
        int randomIndex = Random.Range(0, ObjectPoolingManager.Instance.GetMapPrefabs().Length);
        GameObject firstMap = mapPool.GetFromPool(Vector3.zero, Quaternion.identity, ObjectPoolingManager.Instance.GetMapPrefabs()[randomIndex]);
        ResetMapComponents(firstMap);
        spawnedMaps.Add(firstMap);
        coinPoolManager?.InitializeCoinsForMap(firstMap);

        SpawnNewMap(Vector3.right);
        SpawnNewMap(Vector3.left);
    }

    //tạo map mới
    void SpawnNewMap(Vector3 direction)
    {
        if (spawnedMaps.Count >= 3)
        {
            if (direction == Vector3.right)
            {
                //trả coin về pool
                coinPoolManager?.ReturnCoinsForMap(spawnedMaps[0]);
                mapPool.ReturnToPool(spawnedMaps[0]);
                spawnedMaps.RemoveAt(0);
            }
            else
            {
                //trả coin về pool
                coinPoolManager?.ReturnCoinsForMap(spawnedMaps[spawnedMaps.Count - 1]);
                mapPool.ReturnToPool(spawnedMaps[spawnedMaps.Count - 1]);
                spawnedMaps.RemoveAt(spawnedMaps.Count - 1);
            }
        }

        //tạo map mới và thêm vào spawnedMaps list
        Vector3 spawnPosition = (direction == Vector3.right) ?
            spawnedMaps[spawnedMaps.Count - 1].transform.position + Vector3.right * length :
            spawnedMaps[0].transform.position + Vector3.left * length;
        
        //lấy mapPrefab ngẫu nhiên từ ObjectPoolingManager
        int randomIndex = Random.Range(0, ObjectPoolingManager.Instance.GetMapPrefabs().Length);
        GameObject newMap = mapPool.GetFromPool(spawnPosition, Quaternion.identity, ObjectPoolingManager.Instance.GetMapPrefabs()[randomIndex]);
        ResetMapComponents(newMap);
        coinPoolManager?.InitializeCoinsForMap(newMap);
        if (direction == Vector3.right)
            spawnedMaps.Add(newMap);
        else
            spawnedMaps.Insert(0, newMap);
    }

    //reset các component của map
    void ResetMapComponents(GameObject map)
    {
        MovingPlatform[] platforms = map.GetComponentsInChildren<MovingPlatform>();
        foreach (MovingPlatform platform in platforms)
        {
            platform.ResetPlatform();
        }
    }

    //lấy danh sách các map đã tạo
    public List<GameObject> GetSpawnedMaps()
    {
        return spawnedMaps;
    }
}