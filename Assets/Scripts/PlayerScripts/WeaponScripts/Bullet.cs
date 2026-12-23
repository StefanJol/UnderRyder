using UnityEngine;
using System.Collections;

public class Bullet : MonoBehaviour
{
    public int bulletDamage = 25;
    public GameObject bulletholePrefab;
    public GameObject bloodDecalPrefab;

    void OnCollisionEnter(Collision collision)
    {
        // Check if we hit an enemy hitbox safely - doing this shit because it was throwing a null exception
        EnemyHitbox hitbox = collision.gameObject.GetComponent<EnemyHitbox>();
        SecretWall wall = collision.gameObject.GetComponent<SecretWall>();
        ExplosiveBarrel barrel = collision.gameObject.GetComponent<ExplosiveBarrel>();
        if (wall != null){
            wall.TakeDamage(bulletDamage);
        }
         if (barrel != null){
            barrel.TakeDamage(bulletDamage);
        }













        if (hitbox != null)
        {
            // Route damage to the enemy
            hitbox.OnHitByBullet(bulletDamage);

            // Spawn the blood decal on the enemy surface
            if (bloodDecalPrefab != null && collision.contacts.Length > 0)
            {
                ContactPoint contact = collision.contacts[0];
                Vector3 spawnPos = contact.point + (contact.normal * 0.02f);
                Quaternion spawnRot = Quaternion.FromToRotation(Vector3.back, contact.normal);
               
                GameObject blood = Instantiate(bloodDecalPrefab, spawnPos, spawnRot);
                blood.transform.SetParent(collision.transform);
                // one without parent so after enemy death blood still exists
                contact = collision.contacts[0];
                spawnPos = contact.point + (contact.normal * 0.02f);
                spawnRot = Quaternion.FromToRotation(Vector3.back, contact.normal);
               
                blood = Instantiate(bloodDecalPrefab, spawnPos, spawnRot);
            }
        }
        else
        {
            //  wall or non-enemy surface - spawn a bullethole
            if (bulletholePrefab != null && collision.contacts.Length > 0)
            {
                ContactPoint contact = collision.contacts[0];
                Vector3 spawnPos = contact.point + (contact.normal * 0.005f);
                
                // Align sprite rotation cleanly against the surface normal
                Quaternion spawnRot = Quaternion.FromToRotation(Vector3.back, contact.normal);

                GameObject hole = Instantiate(bulletholePrefab, spawnPos, spawnRot);
                hole.transform.SetParent(collision.transform);
            }
        }

        
        Destroy(gameObject);
    }
}