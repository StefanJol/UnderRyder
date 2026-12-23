using UnityEngine;

public class BackgroundZoomAndDrift : MonoBehaviour
{
    
    public float startScale = 1.25f;
    public float endScale = 1.05f;
    public float zoomDuration = 1.5f;

   
    public Vector2 driftRange = new Vector2(25f, 15f);
    public float driftSpeed = 0.6f;

    private RectTransform rectTransform;
    private Vector2 baseAnchoredPos;
    private float zoomTimer;
    // none of this is mine i copied from youtube.
    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        baseAnchoredPos = rectTransform.anchoredPosition;
        rectTransform.localScale = Vector3.one * startScale;
    }

    private void Update()
    {
      
        if (zoomTimer < zoomDuration)
        {
            zoomTimer += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(zoomTimer / zoomDuration);
            // Smoothstep curve for a natural ease-out
            float smoothT = t * t * (3f - 2f * t);
            float currentScale = Mathf.Lerp(startScale, endScale, smoothT);
            rectTransform.localScale = Vector3.one * currentScale;
        }
        else
        {
            rectTransform.localScale = Vector3.one * endScale;
        }

        // Gently drift between corner offsets using smooth sine/cosine waves
        float time = Time.unscaledTime * driftSpeed;
        float offsetX = Mathf.Sin(time) * driftRange.x;
        float offsetY = Mathf.Cos(time * 0.85f) * driftRange.y;

        rectTransform.anchoredPosition = baseAnchoredPos + new Vector2(offsetX, offsetY);
    }
}
