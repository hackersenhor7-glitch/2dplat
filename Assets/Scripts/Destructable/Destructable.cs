using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Destructable : MonoBehaviour, Idestruct
{

    [Header("Parameter")]
    [SerializeField]
    float destructTime = 0.1f;

    [SerializeField]
    PoolTag destructTag;

    //[HideInInspector]
    public ObjectPool objectPool = null;

    public Destructable splashEffect;

    public event Action<Destructable> OnDestructExpired;

    public ObjectPool ObjectPool
    {
        get { return objectPool; }
        set { objectPool = value; }
    }

    

    public void ReturnToPool()
    {
        if (objectPool == null)
        {
            Debug.LogWarning("ObjectPool is not assigned.");
            return;
        }
        RemoveListener();
        objectPool.ReturnToPool(destructTag, this);
    }

    public void StartDestructCountdown()
    {
        StartCoroutine(DestructCountdown());
    }

    private IEnumerator DestructCountdown()
    {
        yield return new WaitForSeconds(destructTime);
        OnDestructExpired?.Invoke(this);
    }



    public PoolTag GetDestructTag()
    {
        return destructTag;
    }



    private void OnEnable()
    {
        OnDestructExpired += HandleDestructExpired;
    }

    private void OnDisable()
    {
        OnDestructExpired -= HandleDestructExpired;
    }

    public void RemoveListener()
    {
        OnDestructExpired -= HandleDestructExpired;
    }

    private void HandleDestructExpired(Destructable destructable)
    {
        ReturnToPool();
    }

    // public void 



}
