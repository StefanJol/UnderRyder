using UnityEngine;

public class Explosion : MonoBehaviour
{
    public Transform player;
    public float floorOffset = 0.2f;
    private bool hasTriggered = false;
    public Animator ExplosionAnimator;

    void Update()
    {
        // Force the explosion to face the player if assigned
        if (player != null)
        {
            Vector3 lookPosition = new Vector3(player.position.x, transform.position.y, player.position.z);
            transform.LookAt(lookPosition);
        }

        // Check if finished
        if (ExplosionAnimator != null)
        {
            AnimatorStateInfo stateInfo = ExplosionAnimator.GetCurrentAnimatorStateInfo(0);
            bool isInState = stateInfo.IsName("Explode");
            bool isFinished = !ExplosionAnimator.IsInTransition(0) && isInState && stateInfo.normalizedTime >= 1f;
            if (isFinished)
            {
                Destroy(gameObject);
            }
        }
    }

    private void OnTriggerEnter(Collider entity)
    {
        if (entity == null) return;

       // Debug.Log("Trigger hit object: " + entity.gameObject.name + " | Tag: " + entity.gameObject.tag);
        if (entity.gameObject.CompareTag("RedBarrel") ){
            ExplosiveBarrel barrel = entity.GetComponentInParent<ExplosiveBarrel>();
            if (barrel != null)
        {
            barrel.TakeDamage(100);
        }
        }


        if (entity.gameObject.CompareTag("SecretWall") ){
            SecretWall wall = entity.GetComponentInParent<SecretWall>();
             if (wall != null)
        {
            wall.TakeDamage(100);
        }
        }


        if (entity.gameObject.CompareTag("Player"))
        {
            if (player == null)
            {
                player = entity.transform;
            }

            PlayerHealth playerHealth = entity.GetComponentInParent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(50);
            }
        }
        else
        {
            EnemyBaseClass enemy = entity.GetComponentInParent<EnemyBaseClass>();
            if (enemy != null)
            {
                Debug.Log("Finds enemy hitboxe explosion");
                enemy.TakeDamage(50, false);
            }
        }
    }

    void Start()
    {
        if (!hasTriggered && ExplosionAnimator != null)
        {
            hasTriggered = true;
            ExplosionAnimator.SetTrigger("Explode");
        }
        
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }   
    
}
}