using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public PlayerDamageEffect damageEffect;
    public PlayerHealEffect healEffect;
    public int maxHealth = 100;
    public int currentHealth;
    public float DamageShake = 0.5f;
    public void Awake(){
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;
        //Debug.Log("Player took damage, Current health: " + currentHealth);
         ScreenShake shakeScript = FindObjectOfType<ScreenShake>();
        StartCoroutine(shakeScript.Shake(0.12f, DamageShake )); 
        damageEffect.TriggerDamageFlash();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

     public void heal(int healAmount)
    {
        currentHealth += healAmount;
        healEffect.TriggerHealFlash();
        
       
    }
    void Die()
    {
        Debug.Log("Player died!");
        // death stuff
    }
}
