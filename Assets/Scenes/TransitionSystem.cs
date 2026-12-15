using System;
using Coffee.UISoftMask;
using UnityEngine;
using UnityEngine.Video;

public class TransitionSystem : MonoBehaviour
{
    // Signals: other scripts invoke these
    public static Action vid_transition;
    public static Action<bool> img_transition; // true = white
    public static Action vid_finished;
    public static Action transition_finished;


    private static TransitionSystem instance;

    [SerializeField] private GameObject videoScreen, darkImage, whiteImage;
    [SerializeField] private RectTransform maskBase;
    [SerializeField] private MaskingShape marisaMask;
    [SerializeField] private VideoPlayer video;
    [SerializeField] private float growTime = 2f;
    [SerializeField] private Vector2 maxSize = new Vector2(6000f, 6000f);

    private RectTransform shape;

    private void Awake()
    {
        if (instance != null)
        {
            gameObject.SetActive(false); // stops the copy from listening
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        shape = marisaMask.GetComponent<RectTransform>();
        maskBase.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        vid_transition += SmallToBig;
        img_transition += ClearUp;
    }

    private void OnDisable()
    {
        vid_transition -= SmallToBig;
        img_transition -= ClearUp;
    }

    private async void SmallToBig()
    {
        if (maskBase.gameObject.activeSelf) return; // already running

        videoScreen.SetActive(true);
        darkImage.SetActive(false);
        whiteImage.SetActive(false);
        marisaMask.maskingMethod = MaskingShape.MaskingMethod.Additive;
        maskBase.sizeDelta = shape.sizeDelta = Vector2.zero;
        maskBase.gameObject.SetActive(true);

        video.Prepare();
        while (!video.isPrepared) await Awaitable.NextFrameAsync(destroyCancellationToken);
        video.Play();

        await Grow();
        while (video.isPlaying) await Awaitable.NextFrameAsync(destroyCancellationToken);

        vid_finished?.Invoke(); // loads the game
        await Awaitable.NextFrameAsync(destroyCancellationToken); // keeps Title hidden while it loads
        maskBase.gameObject.SetActive(false);

    }

    private async void ClearUp(bool useWhite)
    {
        while (maskBase.gameObject.activeSelf) await Awaitable.NextFrameAsync(destroyCancellationToken);

        videoScreen.SetActive(false);
        darkImage.SetActive(!useWhite);
        whiteImage.SetActive(useWhite);
        marisaMask.maskingMethod = MaskingShape.MaskingMethod.Subtract;
        maskBase.sizeDelta = maxSize;
        shape.sizeDelta = Vector2.zero;
        maskBase.gameObject.SetActive(true);

        await Awaitable.NextFrameAsync(destroyCancellationToken); // let a new scene load
        await Awaitable.NextFrameAsync(destroyCancellationToken);

        //PlayerController player = FindAnyObjectByType<PlayerController>();
        //if (player != null) player.canControl = false;

        await Grow();
        maskBase.gameObject.SetActive(false);
        transition_finished?.Invoke();

    }

    private async Awaitable Grow()
    {
        for (float t = 0f; t < growTime; t += Time.unscaledDeltaTime)
        {
            shape.sizeDelta = maxSize * (t / growTime);
            await Awaitable.NextFrameAsync(destroyCancellationToken);
        }
        shape.sizeDelta = maxSize;
    }
}