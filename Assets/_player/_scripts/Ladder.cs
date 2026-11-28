using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Ladder : MonoBehaviour
{
    private Collider2D col;

    public float CenterX
    {
        get
        {
            if (col == null) col = GetComponent<Collider2D>();
            return col.bounds.center.x;
        }
    }

    public float BottomY
    {
        get
        {
            if (col == null) col = GetComponent<Collider2D>();
            return col.bounds.min.y;
        }
    }

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }
}