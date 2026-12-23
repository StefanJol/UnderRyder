using UnityEngine;

public class ExplosiveBarrel : MonoBehaviour
{
    public GameObject explosionPrefab;
    public int health = 34;
    public void TakeDamage(int bulletDamage){
        health -= bulletDamage;
        if (health < 1) {
         if (explosionPrefab != null)
            {
                Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            }
        Destroy(gameObject);
        }
    }
}
