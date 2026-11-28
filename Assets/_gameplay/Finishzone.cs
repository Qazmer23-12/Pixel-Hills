using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Finishzone : MonoBehaviour
{
    private bool triggered;

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;
        
        var player = other.GetComponentInParent<PlayerController2D>();
        if(player == null) return;

        triggered = true;
        player.SetInputEnabled(false);

        if(LevelStats.Instance != null)
        {
            LevelStats.Instance.CompleteLevel();
        }
    }
}
