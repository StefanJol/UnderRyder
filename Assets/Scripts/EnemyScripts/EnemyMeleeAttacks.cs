using UnityEngine;

public class EnemyMeleeAttacks : MonoBehaviour
{
    
     private EnemyBaseClass enemyBase;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemyBase = GetComponentInParent<EnemyBaseClass>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player entered melee attack range!");

            
             enemyBase.MeleeAttackPossible(true);
            
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player left melee attack range!");

            
             enemyBase.MeleeAttackPossible(false);
            
        }
    }
}
