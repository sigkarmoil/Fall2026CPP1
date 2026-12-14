using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class SceneControl : MonoBehaviour
{
    [Header("Objects")]
    [SerializeField] private RectTransform layingDown;
    [SerializeField] private CanvasGroup title;
    [SerializeField] private GameObject buttonContainer;

    [Header("Timing (seconds)")]
    [SerializeField] private float startDelay = 7f;
    [SerializeField] private float moveDuration = 7f;
    [SerializeField] private float fadeDuration = 3f;

    [Header("Laying Down End Values")]
    [SerializeField] private Vector2 targetPosition = new Vector2(-1f, 102f);
    [SerializeField] private float targetScale = 0.212028f;
    private void Awake()
    {
        layingDown.anchoredPosition = new Vector2(-108f, -201f);
        layingDown.localScale = new Vector3(0.4243939f, 0.4243939f, 1f);
    }
    private IEnumerator Start()
    {
        // Hide things first
        title.alpha = 0f;
        buttonContainer.SetActive(false);

        yield return new WaitForSeconds(startDelay);

        // Move and shrink
        Vector2 startPosition = layingDown.anchoredPosition;
        Vector3 startScale = layingDown.localScale;
        Vector3 endScale = new Vector3(targetScale, targetScale, 1f);

        for (float time = 0f; time < moveDuration; time += Time.deltaTime)
        {
            float t = time / moveDuration;
            layingDown.anchoredPosition = Vector2.Lerp(startPosition, targetPosition, t);
            layingDown.localScale = Vector3.Lerp(startScale, endScale, t);
            yield return null;
        }

        layingDown.anchoredPosition = targetPosition;
        layingDown.localScale = endScale;

        // Fade in title
        for (float time = 0f; time < fadeDuration; time += Time.deltaTime)
        {
            title.alpha = time / fadeDuration;
            yield return null;
        }

        title.alpha = 1f;

        // Show buttons
        buttonContainer.SetActive(true);
    }
}