using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WhiteScreenFade : MonoBehaviour
{
    // Other scripts can invoke these or listen to them
    public static Action fade_in;
    public static Action fade_out;
    public static Action fade_in_finished;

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
        float before = whiteScreen.alpha;
        whiteScreen.alpha = Mathf.MoveTowards(before, target, speed * Time.unscaledDeltaTime);

        if (before != 1f && whiteScreen.alpha == 1f && SceneManager.GetActiveScene().name == "GameEnds")
            fade_in_finished?.Invoke();
    }
}