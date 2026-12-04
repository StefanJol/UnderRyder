using UnityEngine;

public class EnemyDetectionRange : MonoBehaviour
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
            //Debug.Log("Player entered vision cone!");

            
             enemyBase.OnPlayerDetected();
            
        }
    }
}
