using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pickup : Destructable
{
    public enum pickupType { coin,gem,health}

    public pickupType pt;
    //[SerializeField] GameObject PickupEffect;

    void Start()
    {
        RegisterPickup();
        objectPool = GameManager.instance.GetObjectPool();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(pt == pickupType.coin)
        {
            if(collision.gameObject.tag == "Player")
            {
                GameManager.instance.IncrementCoinCount();

                var destructEffect = objectPool.SpawnFromPool(PoolTag.DestructableEffect, transform.position, Quaternion.identity);
                var destructComponenet = destructEffect.GetComponent<Destructable>();
                destructComponenet.ObjectPool = objectPool;
                destructComponenet.StartDestructCountdown();

                StartDestructCountdown(); // return it to the pull
                // Instantiate(PickupEffect, transform.position, Quaternion.identity);

                // Destroy(this.gameObject,0.2f);
                
            }
            
        }

        if (pt == pickupType.gem)
        {
            if (collision.gameObject.tag == "Player")
            {
                GameManager.instance.IncrementGemCount();
            
                // Instantiate(PickupEffect, transform.position, Quaternion.identity);

               // StartDestructCountdown();

            }

        }
    }

    public void RegisterPickup()
    {
        GameManager.instance.AddPickupToList(this);
    }
}
