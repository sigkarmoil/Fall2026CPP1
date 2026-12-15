using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SceneControl : MonoBehaviour
{
    public static Action drop_finished;

    [Header("Objects")]
    [SerializeField] private RectTransform layingDown;
    [SerializeField] private CanvasGroup title;
    [SerializeField] private GameObject buttonContainer;
    [SerializeField] private AudioSource titleSong;
    private SFX sfx;

    [Header("Blur")]
    [SerializeField] private Image blurLeft;
    [SerializeField] private Image blurRight;
    [SerializeField] private float blurSeconds = 1f;
    [SerializeField] private float blurAlpha = 0.3f;
    [SerializeField] private float leftTargetX = -20f;
    [SerializeField] private float rightTargetX = 20f;

    [Header("Timing (seconds)")]
    [SerializeField] private float startDelay = 7f;
    [SerializeField] private float moveDuration = 7f;
    [SerializeField] private float fadeDuration = 3f;
    [SerializeField] private float thudDelay = 2f;

    [Header("Laying Down End Values")]
    [SerializeField] private Vector2 targetPosition = new Vector2(-1f, 102f);
    [SerializeField] private float targetScale = 0.4243939f;

    private void Awake()
    {
        sfx = FindAnyObjectByType<SFX>(); ;
        layingDown.anchoredPosition = new Vector2(5f, -214f);
        layingDown.localScale = new Vector3(0.3561053f, 0.3561053f, 1f);
        
    }

    private void OnEnable() => drop_finished += OnDropFinished;
    private void OnDisable() => drop_finished -= OnDropFinished;

    private IEnumerator Start()
    {
        title.alpha = 0f;
        buttonContainer.SetActive(false);
        sfx.sfx_citynoise.Play();

        yield return new WaitForSeconds(startDelay);
        yield return Blur();
        sfx.sfx_thud.Play();
        yield return new WaitForSeconds(thudDelay);
        yield return Drop();

        drop_finished?.Invoke();
    }

    private IEnumerator Blur()
    {
        Vector2 leftStart = blurLeft.rectTransform.anchoredPosition;
        Vector2 rightStart = blurRight.rectTransform.anchoredPosition;
        Vector2 leftEnd = new Vector2(leftTargetX, leftStart.y);
        Vector2 rightEnd = new Vector2(rightTargetX, rightStart.y);

        for (float time = 0f; time < blurSeconds * 2f; time += Time.deltaTime)
        {
            float e = Mathf.PingPong(time, blurSeconds) / blurSeconds;
            float a = Mathf.Lerp(1f, blurAlpha, e);

            blurLeft.rectTransform.anchoredPosition = Vector2.Lerp(leftStart, leftEnd, e);
            blurRight.rectTransform.anchoredPosition = Vector2.Lerp(rightStart, rightEnd, e);
            blurLeft.canvasRenderer.SetAlpha(a);
            blurRight.canvasRenderer.SetAlpha(a);
            yield return null;
        }

        blurLeft.rectTransform.anchoredPosition = leftStart;
        blurRight.rectTransform.anchoredPosition = rightStart;
        blurLeft.canvasRenderer.SetAlpha(1f);
        blurRight.canvasRenderer.SetAlpha(1f);
        blurLeft.canvasRenderer.SetAlpha(0f);
        blurRight.canvasRenderer.SetAlpha(0f);
    }

    private IEnumerator Drop()
    {
        //layingDown.localScale = new Vector3(0.4243939f, 0.4243939f, 1f);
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
    }

    private void OnDropFinished()
    {
        sfx.sfx_citynoise.Stop();
        titleSong.Play();
        StartCoroutine(ShowTitle());
    }

    private IEnumerator ShowTitle()
    {
        for (float time = 0f; time < fadeDuration; time += Time.deltaTime)
        {
            title.alpha = time / fadeDuration;
            yield return null;
        }

        title.alpha = 1f;
        buttonContainer.SetActive(true);
    }
}