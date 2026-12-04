using UnityEngine;

public class BloodAnimationHandler : MonoBehaviour
{
    public float destroyDelay = 1f; //anim length

    void Start()
    {
        // Randomize rotation 
        transform.Rotate(0, 0, Random.Range(0f, 360f), Space.Self);

        // Destroy the  after animation finishes playing
        Destroy(gameObject, destroyDelay);
    }
}