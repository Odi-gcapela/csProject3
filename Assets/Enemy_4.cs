using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(EnemyShield))]
public class Enemy_4 : Enemy {

    [Header("Enemy_4 Inscribed Fields")]
    public float duration = 4;


    private EnemyShield[] allShields;
    private EnemyShield thisShield;

    void Start()
    {
        allShields = GetComponentsInChildren<EnemyShield>();
        thisShield = GetComponent<EnemyShield>();

        
    }
    

    void OnCollisionEnter(Collision coll) {
        GameObject otherGO = coll.gameObject;
        ProjectileHero p = otherGO.GetComponent<ProjectileHero>();
        if (p != null) {
            Destroy(otherGO);
            if (bndCheck.isOnScreen) {
                GameObject hitGO = coll.contacts[0].thisCollider.gameObject;
                if (hitGO == otherGO) {
                    hitGO = coll.contacts[0].otherCollider.gameObject;
                }

            
                bool shieldFound = false;

                foreach (EnemyShield es in allShields) {
                    if (es.gameObject == hitGO) {
                        
                        shieldFound = true;
                    }
                }

            
                if (thisShield.isActive) return;


                Destroy(gameObject);
            }
        } else {
            Debug.Log("Enemy_4 hit by non-ProjectileHero: " + otherGO.name);
        }
    }
}
