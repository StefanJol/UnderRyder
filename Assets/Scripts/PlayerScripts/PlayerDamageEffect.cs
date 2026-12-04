using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerDamageEffect : MonoBehaviour
{
    public Image damageVignetteImage; 
    public float flashDuration = 0.5f; 
    public float maxAlpha = 0.15f;    

    private Coroutine flashCoroutine;

    
    public void TriggerDamageFlash()
    {
        
           if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
        }
        flashCoroutine = StartCoroutine(FadeRoutine());
        
    }

    private IEnumerator FadeRoutine()
    {
        Color color = damageVignetteImage.color;
        
        //
        color.a = maxAlpha;
        damageVignetteImage.color = color;

        float elapsedTime = 0f;

        // Smoothly fade alpha back down to 0 over the specified duration
        while (elapsedTime < flashDuration)
        {
            elapsedTime += Time.deltaTime;
            color.a = Mathf.Lerp(maxAlpha, 0f, elapsedTime / flashDuration);
            damageVignetteImage.color = color;
            yield return null;
        }

        // Ensure it's completely cleared at the end
        color.a = 0f;
        damageVignetteImage.color = color;
        flashCoroutine = null;
    }
}