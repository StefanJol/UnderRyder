using UnityEngine;

public class SecretWall : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public int health = 100;
    public void TakeDamage(int bulletDamage){
        health -= bulletDamage;
        if (health < 1) Destroy(gameObject);
    }
}
