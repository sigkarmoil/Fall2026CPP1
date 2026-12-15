using System;
using System.Collections;
using UnityEngine;

public class DeliverySequence : MonoBehaviour
{
    public static Action delivery_start;
    public static Action delivery_finished;

    [SerializeField] RectTransform burger;
    [SerializeField] RectTransform drone;
    [SerializeField] CanvasGroup shadow;
    [SerializeField] CanvasGroup burgerGroup;
    [SerializeField] CanvasGroup droneGroup;

    [Header("Start positions")]
    [SerializeField] Vector2 burgerStart = new Vector2(-129, 288.7912f);
    [SerializeField] Vector2 droneStart = new Vector2(-129, 347);

    [Header("Move 1: burger + drone + shadow")]
    [SerializeField] Vector2 burgerEnd;
    [SerializeField] Vector2 droneEnd;
    [SerializeField] float seconds = 2f;
    [SerializeField] float accel1 = 3f;

    [Header("Move 2: drone only")]
    [SerializeField] Vector2 droneEnd2 = new Vector2(144, 254);
    [SerializeField] float angle = 15f;
    [SerializeField] float seconds2 = 2f;
    [SerializeField] float accel2 = 1.5f;

    void OnEnable() => delivery_start += Play;
    void OnDisable() => delivery_start -= Play;

    void Start()
    {
        burger.anchoredPosition = burgerStart;
        drone.anchoredPosition = droneStart;
        shadow.alpha = 0;
    }

    void Play() => StartCoroutine(Deliver());

    IEnumerator Deliver()
    {
        burgerGroup.alpha = 1;
        droneGroup.alpha = 1;
        for (float t = 0; t < 1; t += Time.deltaTime / seconds)
        {
            float e = Mathf.Pow(t, accel1);
            burger.anchoredPosition = Vector2.Lerp(burgerStart, burgerEnd, e);
            drone.anchoredPosition = Vector2.Lerp(droneStart, droneEnd, e);
            shadow.alpha = t;
            yield return null;
        }
        burger.anchoredPosition = burgerEnd;
        drone.anchoredPosition = droneEnd;
        shadow.alpha = 1;

        Quaternion rotStart = drone.localRotation;
        Quaternion rotEnd = rotStart * Quaternion.Euler(0, 0, angle);

        for (float t = 0; t < 1; t += Time.deltaTime / seconds2)
        {
            float e = Mathf.Pow(t, accel2);
            drone.anchoredPosition = Vector2.Lerp(droneEnd, droneEnd2, e);
            drone.localRotation = Quaternion.Slerp(rotStart, rotEnd, e);
            yield return null;
        }
        drone.anchoredPosition = droneEnd2;
        drone.localRotation = rotEnd;

        bool faded = false;
        Action onFaded = () => faded = true;
        WhiteScreenFade.fade_in_finished += onFaded;
        WhiteScreenFade.fade_in?.Invoke();
        yield return new WaitUntil(() => faded);
        WhiteScreenFade.fade_in_finished -= onFaded;

        delivery_finished?.Invoke();
    }
}