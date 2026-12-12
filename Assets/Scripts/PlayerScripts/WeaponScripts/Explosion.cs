using UnityEngine;

public class Explosion : MonoBehaviour
{
    public GameObject player;
    public float floorOffset = 0.2f;
    private bool hasTriggered = false;
    public Animator ExplosionAnimator;
    

    void Update(){
        // Force the explosion to face the player
            Vector3 lookPosition = new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z);
            transform.LookAt(lookPosition);

            // check if finished
            AnimatorStateInfo stateInfo = ExplosionAnimator.GetCurrentAnimatorStateInfo(0);
            bool isInState = stateInfo.IsName("Explode");
            bool isFinished = !ExplosionAnimator.IsInTransition(0) && isInState && stateInfo.normalizedTime >= 1f;
            if (isFinished){
                Destroy(gameObject);
            }

    }

 private void OnTriggerEnter(Collider entity)
    {
        Debug.Log("Trigger hit object: " + entity.gameObject.name + " | Tag: " + entity.gameObject.tag);
            if (entity.gameObject.tag == "Player") {
                // Damage to player
                PlayerHealth playerHealth = entity.GetComponentInParent<PlayerHealth>();
                playerHealth.TakeDamage(50);
            }else{

            
                // Damage to enemy
                EnemyBaseClass enemy = entity.GetComponentInParent<EnemyBaseClass>();
            if (enemy != null)
            {
                Debug.Log("Finds enemy hitboxe explosion");
            // Route damage to the enemy
            enemy.TakeDamage(50, false);
            
            }
            
            
            }
        


    }   
    
    void Start(){
        if (hasTriggered == false)
        {
            hasTriggered = true;
            ExplosionAnimator.SetTrigger("Explode");


        }
    }
    






}
