using UnityEngine;

public class Rocket : MonoBehaviour
{
    float speed = 12f;
    public float maxLifetime = 5f;
    public GameObject explosionPrefab;
    public GameObject explosionMarkPrefab;
    public float markSurfaceOffset = 0.02f;

    public Rigidbody rb;
    private bool hasDetonated = false;

   

    void Start()
    {
        Destroy(gameObject, maxLifetime);
    }

    void FixedUpdate()
    {
        if (rb != null)
        {
            rb.linearVelocity = transform.forward * speed;
        }
        else
        {
            transform.position += transform.forward * speed * Time.fixedDeltaTime;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (hasDetonated) return;
        hasDetonated = true;

        Vector3 hitPoint = transform.position;
        Vector3 hitNormal = -transform.forward;
        Transform hitSurface = null;

        if (collision.contacts.Length > 0)
        {
            ContactPoint contact = collision.contacts[0];
            hitPoint = contact.point;
            hitNormal = contact.normal;
            hitSurface = collision.transform;
        }

        // Spawn the explosion blast prefab at the impact point
        
            Instantiate(explosionPrefab, hitPoint, Quaternion.identity);
        

        // Spawn the scorch mark aligned to the exact surface normal
        
            Vector3 markPos = hitPoint + hitNormal * markSurfaceOffset;
            Quaternion markRot = Quaternion.LookRotation(hitNormal);
            GameObject mark = Instantiate(explosionMarkPrefab, markPos, markRot);

            // Parent to the hit surface (floor/wall/prop), NOT the explosion
            if (hitSurface != null)
            {
                mark.transform.SetParent(hitSurface, true);
            }
        

        Destroy(gameObject);
    }
}
