using System.Collections;
using UnityEngine;

public class ScreenShake : MonoBehaviour
{
    public IEnumerator Shake(float duration, float magnitude)
    {
        // Store the original local rotation instead of position
        Quaternion originalRotation = transform.localRotation;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            // Generate random rotation offsets for pitch and yaw
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            // Apply rotation offset relative to the original rotation
            transform.localRotation = originalRotation * Quaternion.Euler(x, y, 0f);

            elapsed += Time.deltaTime;
            yield return null;
        }

        // Snap right back to the original rotation when done
        transform.localRotation = originalRotation;
    }
}