using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    [Header("Parameter")]
    [SerializeField]
    List<Pool> pools;

    Dictionary<PoolTag, Queue<Destructable>> poolDictionary;

    void Start()
    {
        Initialize();
    }

    public void Initialize()
    {
        poolDictionary = new Dictionary<PoolTag, Queue<Destructable>>();

        for (int poolIndex = 0; poolIndex < pools.Count; poolIndex++)
        {
            Pool pool = pools[poolIndex];
            Queue<Destructable> objectPool = new Queue<Destructable>();

            for (int i = 0; i < pool.Size; i++)
            {
                Destructable obj = Instantiate(pool.Prefab).GetComponent<Destructable>();
                obj.gameObject.SetActive(false);
                objectPool.Enqueue(obj);

                // if its a ui parents it under a canvas
                // obj.transform.SetParent(obj.m_IsUIDestruct ? m_uiTransformParent : transform);
            }

            poolDictionary.Add(pool.Tag, objectPool);
        }
    }

    public Destructable SpawnFromPool(PoolTag tag, Vector3 position, Quaternion rotation)
    {
        if (!poolDictionary.ContainsKey(tag))
        {
            Debug.LogWarning($"Pool with tag {tag} doesn't exist.");
            return null;
        }

        Queue<Destructable> objectPool = poolDictionary[tag];
        Destructable objectToSpawn = null;

        // Check if there are inactive objects available
        if (objectPool.Count > 0)
        {
            objectToSpawn = objectPool.Dequeue();
        }
        else
        {
            // If no inactive objects are available, instantiate a new one
            Pool pool = pools.Find(p => p.Tag == tag);
            if (pool != null)
            {
                objectToSpawn = Instantiate(pool.Prefab);
                objectToSpawn.transform.position = position;
                objectToSpawn.transform.rotation = rotation;
                objectToSpawn.transform.SetParent(transform);
            }
        }

        // Activate and position the spawned object
        if (objectToSpawn != null)
        {
            objectToSpawn.gameObject.SetActive(true);
            objectToSpawn.transform.position = position;
            objectToSpawn.transform.rotation = rotation;
        }

        return objectToSpawn;
    }

    public void ReturnToPool(PoolTag tag, Destructable objectToReturn)
    {
        if (!poolDictionary.ContainsKey(tag))
        {
            return;
        }

        objectToReturn.gameObject.SetActive(false);
        poolDictionary[tag].Enqueue(objectToReturn);
    }
}


[System.Serializable]
public class Pool
{
    public PoolTag Tag;
    public Destructable Prefab;
    public int Size;
}

public enum PoolTag
{
    DestructableEffect = 0,
    coins = 1
    
}