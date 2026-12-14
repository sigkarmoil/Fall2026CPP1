using System;
using UnityEngine;

public class WhiteScreenFade : MonoBehaviour
{
    // Other scripts can invoke these or listen to them
    public static Action fade_in;
    public static Action fade_out;

    [SerializeField] private CanvasGroup whiteScreen;
    [SerializeField] public float fadeInTime = 3f;
    [SerializeField] public float fadeOutTime = 4f;

    private float target;
    private float speed; // alpha per second

    private void OnEnable()
    {
        fade_in += FadeIn;
        fade_out += FadeOut;
    }

    private void OnDisable()
    {
        fade_in -= FadeIn;
        fade_out -= FadeOut;
    }

    private void FadeIn()
    {
        target = 1f;
        speed = 1f / fadeInTime;
    }

    private void FadeOut()
    {
        target = 0f;
        speed = 1f / fadeOutTime;
    }

    private void Update()
    {
        whiteScreen.alpha = Mathf.MoveTowards(whiteScreen.alpha, target, speed * Time.unscaledDeltaTime);
    }
}