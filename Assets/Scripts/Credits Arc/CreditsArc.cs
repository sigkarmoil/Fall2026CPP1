using System;
using UnityEngine;

public class CreditsArc : MonoBehaviour
{
    [Serializable]
    private class ArcImage
    {
        public RectTransform image;
        public Vector2 startPos; // Pos X, Pos Y
        public Vector2 endPos;
        public float padding;    // added to the arc height
        public float gapAfter = 1.4f;

    }


    [SerializeField] private ArcImage[] images = new ArcImage[4];
    [SerializeField] private float delay = 2f;
    [SerializeField] private float moveTime = 5f;
    [SerializeField] private float startScale = 0.8f;
    [SerializeField] private float endScale = 1.2f;


    private async void Start()
    {
        // Hide everything at its start spot
        foreach (ArcImage item in images)
        {
            item.image.anchoredPosition = item.startPos;
            item.image.localScale = Vector3.one * startScale;
            item.image.gameObject.SetActive(false);
        }

        await Awaitable.WaitForSecondsAsync(delay, destroyCancellationToken);

        float elapsed = 0f;
        float totalTime = moveTime;
        for (int i = 0; i < images.Length - 1; i++) totalTime += images[i].gapAfter;

        while (elapsed < totalTime)
        {
            elapsed += Time.deltaTime;
            float startTime = 0f; // when this item appears

            for (int i = 0; i < images.Length; i++)
            {
                ArcImage item = images[i];
                float t = (elapsed - startTime) / moveTime;
                startTime += item.gapAfter; // the next item waits this much longer

                if (t < 0f) continue;
                t = Mathf.Min(t, 1f);
                item.image.gameObject.SetActive(true);

                float height = item.image.rect.height;
                float arc = 4f * height * t * (1f - t);

                item.image.anchoredPosition = Vector2.Lerp(item.startPos, item.endPos, t) + Vector2.up * (arc + item.padding);
                item.image.localScale = Vector3.one * Mathf.Lerp(startScale, endScale, t);
            }

            await Awaitable.NextFrameAsync(destroyCancellationToken);
        }
    }
}