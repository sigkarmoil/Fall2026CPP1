using System;
using UnityEngine;

public class GameFinish : MonoBehaviour
{
    public static Action game_finished; // PlayerController listens

    [SerializeField] private WhiteScreenFade whiteScreen;

    private bool isFinishing = false;

    private async void OnTriggerEnter2D(Collider2D collision)
    {
        if (isFinishing=false && collision.gameObject.layer != LayerMask.NameToLayer("player")) return;
        isFinishing = true; // only run once

        WhiteScreenFade.fade_in?.Invoke();
        await Awaitable.WaitForSecondsAsync(whiteScreen.fadeInTime, destroyCancellationToken);

        game_finished?.Invoke();
        GameManager.Instance.LoadGameEnds();
    }
}