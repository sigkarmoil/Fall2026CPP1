
using UnityEngine;

public class GameFinish : MonoBehaviour
{
    [SerializeField] GameManager manager;
    [SerializeField] PlayerController player;


    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("player"))
        {
            manager.LoadGameEnds();
        }
    }



}
