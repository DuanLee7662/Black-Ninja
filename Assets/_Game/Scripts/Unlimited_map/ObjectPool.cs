using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    private List<GameObject> pool = new List<GameObject>();
    [SerializeField] private Transform parentTransform;
    private int lastUsedIndex = -1; // Theo dõi object cuối cùng được sử dụng

    public void InitializePool(GameObject prefab, int poolSize, Transform parent = null)
    {
        if (prefab == null)
        {
            Debug.LogError("Prefab is null! Cannot initialize pool.");
            return;
        }

        parentTransform = parent ?? transform;

        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(prefab);
            obj.transform.SetParent(parentTransform);
            obj.SetActive(false);
            pool.Add(obj);
        }
    }

    public GameObject GetFromPool(Vector3 position, Quaternion rotation, GameObject prefab = null)
    {
        // Tìm object tiếp theo trong danh sách theo kiểu luân phiên
        int startIndex = (lastUsedIndex + 1) % pool.Count; // Bắt đầu từ object sau object cuối cùng được dùng
        for (int i = 0; i < pool.Count; i++)
        {
            int currentIndex = (startIndex + i) % pool.Count;
            GameObject obj = pool[currentIndex];
            if (!obj.activeInHierarchy)
            {
                obj.transform.position = position;
                obj.transform.rotation = rotation;
                obj.transform.SetParent(parentTransform);
                obj.SetActive(true);
                lastUsedIndex = currentIndex; // Cập nhật chỉ số cuối cùng được dùng
                // Debug.Log("Reused object at index " + currentIndex + " from pool.");
                return obj;
            }
        }

        // Nếu không còn object nào, tạo mới
        GameObject newObj = Instantiate(prefab != null ? prefab : pool[0], position, rotation);
        newObj.transform.SetParent(parentTransform);
        pool.Add(newObj);
        lastUsedIndex = pool.Count - 1; // Cập nhật chỉ số cho object mới
        Debug.LogWarning("Pool exhausted, created new object. New pool size: " + pool.Count);
        return newObj;
    }

    public void ReturnToPool(GameObject obj)
    {
        obj.SetActive(false);
        obj.transform.SetParent(parentTransform);
    }
}