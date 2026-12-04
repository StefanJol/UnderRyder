using UnityEngine;

public class HealthPickup : MonoBehaviour
{   

    public float bobSpeed = 2f;
    public float bobHeight = 0.25f;
    private Vector3 startPosition;
    public GameObject player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private PlayerHealth playerHealthScript;
    private PlayerHealEffect playerHealEffect;
    void Start()
    {
        playerHealEffect = player.GetComponent<PlayerHealEffect>();
        playerHealthScript = player.GetComponent<PlayerHealth>();
        startPosition = transform.position;
    }

   void Update(){
        Vector3 lookPosition = new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z);
        transform.LookAt(lookPosition);

         float newY = startPosition.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;

            transform.position = new Vector3(
                startPosition.x,
                newY,
                startPosition.z
            );
    }
     private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerHealthScript.currentHealth += 40;
            playerHealEffect.TriggerHealFlash();
            Destroy(gameObject);
        }
    }
}
