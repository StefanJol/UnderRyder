using System.Collections;
using UnityEngine;
using UnityEngine.AI;
public class EnemyBaseClass : MonoBehaviour
{   
    private Renderer[] targetRenderers;
    private Color[] originalColors;
    private Coroutine flashRoutine;
    public GameObject View;
    public int HeadShotModifier = 3;
    public int maxHealth = 100;
    public int currentHealth;
    public bool hasSeenPlayer = false;
    public Transform playerTransform;
    public GameObject enemySprite;
    public NavMeshAgent agent;
    public bool isInMeleeRange = false;
    public float attackCooldown = 1.5f; 
    private float lastAttackTime = 0f;
    public int attackDamage = 10;
    private PlayerHealth playerHealthScript;
    
    void Start()
    {
        GameObject playerObj = GameObject.FindWithTag("Player");
        playerHealthScript = playerObj.GetComponent<PlayerHealth>();
        currentHealth = maxHealth;

        // Find all renderers in this object and its children (Head, Body, etc.)
        targetRenderers = GetComponentsInChildren<Renderer>();
        
        // Store their original colors
        originalColors = new Color[targetRenderers.Length];
        for (int i = 0; i < targetRenderers.Length; i++)
        {
            originalColors[i] = targetRenderers[i].material.color;
        }
    }

    public void OnPlayerDetected(){
        hasSeenPlayer = true;
        
    }
   // public int counter = 1;
    void Update(){
        if (hasSeenPlayer){
            
            agent.SetDestination(playerTransform.position);

            // Force the enemy to face the player
            Vector3 lookPosition = new Vector3(playerTransform.position.x, transform.position.y, playerTransform.position.z);
            transform.LookAt(lookPosition);

            if (Time.time >= lastAttackTime + attackCooldown && isInMeleeRange)
                {
                    PerformAttack();
                  //  Debug.Log("attacked" + counter);
                    // Update the timestamp of the last attack
                    lastAttackTime = Time.time;
                    //counter++;
                }
        }



    }

    public void PerformAttack(){
        // play animation
        
       // Debug.Log("attacked function");
        // if player is here by end of animation, do damage
        playerHealthScript.TakeDamage(attackDamage);
    }
    
    public void MeleeAttackPossible(bool melee){
        isInMeleeRange = melee;
    }


    public void TakeDamage(int damage, bool isHeadshot)
    {
        // Apply headshot
       
        int finalDamage = isHeadshot ? damage * HeadShotModifier : damage;
        currentHealth -= finalDamage;

        
        TriggerFlash();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void TriggerFlash()
    {
        if (targetRenderers == null || targetRenderers.Length == 0) return;

        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
        }

        flashRoutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        // Turn all renderers red
        foreach (Renderer r in targetRenderers)
        {
            r.material.color = Color.red;
        }

        yield return new WaitForSeconds(0.15f);

        // Restore original colors
        for (int i = 0; i < targetRenderers.Length; i++)
        {
            targetRenderers[i].material.color = originalColors[i];
        }

        flashRoutine = null;
    }

    void Die()
    {
        //Debug.Log(gameObject.name + " died!");
        Destroy(gameObject); // Destroys the enemy body
    }
}