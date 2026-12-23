using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonTextHoverColor : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public TMP_Text label;
    public Color normalColor = Color.white;
    public Color hoverColor = Color.yellow;

    
    public float appearDelay = 4f;
    public float fadeDuration = 0.75f;
    public bool blockRaycastsWhenHidden = true;

    private CanvasGroup canvasGroup;
    private bool isHovered;
    private bool isVisible;

    private void Awake()
    {
        EnsureReferences();
        if (label != null)
        {
            label.color = normalColor;
        }
    }

    private void EnsureReferences()
    {
        if (canvasGroup == null)
        {
            canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
        }

        if (label == null)
        {
            label = GetComponentInChildren<TMP_Text>();
        }
    }

    private void OnEnable()
    {
        EnsureReferences();

        isHovered = false;
        isVisible = false;
        canvasGroup.alpha = 0f;

        if (blockRaycastsWhenHidden)
        {
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }

        if (label != null)
        {
            label.color = normalColor;
        }

        StopAllCoroutines();
        StartCoroutine(AppearAfterDelay());
    }

    private IEnumerator AppearAfterDelay()
    {
        float timer = 0f;
        while (timer < appearDelay)
        {
            timer += Time.unscaledDeltaTime;
            yield return null;
        }

        float fadeTimer = 0f;
        while (fadeTimer < fadeDuration)
        {
            fadeTimer += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Clamp01(fadeTimer / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        isVisible = true;

        if (label != null)
        {
            label.color = isHovered ? hoverColor : normalColor;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
        if (isVisible && label != null)
        {
            label.color = hoverColor;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        if (label != null)
        {
            label.color = normalColor;
        }
    }

    private void OnDisable()
    {
        isHovered = false;
        isVisible = false;
        if (label != null)
        {
            label.color = normalColor;
        }
    }
}
