using UnityEngine;
using UnityEngine.Tilemaps;

public class CameraFollow2D : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;
    [SerializeField] private Vector2 offset = new Vector2(0f, 1f);
    [SerializeField] private float smoothTime = 0.15f;

    [Header("Level Bounds (optional)")]
    [SerializeField] private bool useBounds = false;
    [SerializeField] private Tilemap boundsTilemap;   

    private Camera cam;

    private Vector3 velocity;

    private void Start()
    {
        if(target == null)
        {
            var player = FindAnyObjectByType<PlayerController2D>();
            if(player != null ) target = player.transform;
        }

        if(target != null)
            transform.position = GetDesiredPosition();
    }

    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        if (target == null) return;

        transform.position = Vector3.SmoothDamp(
            transform.position, GetDesiredPosition(), ref velocity, smoothTime);
    }

    private Vector3 GetDesiredPosition()
    {
        float x = target.position.x + offset.x;
        float y = target.position.y + offset.y;

        if (useBounds && boundsTilemap != null)
        {
            Bounds level = boundsTilemap.localBounds;
            Vector3 min = boundsTilemap.transform.TransformPoint(level.min);
            Vector3 max = boundsTilemap.transform.TransformPoint(level.max);

            float halfHeight = cam.orthographicSize;
            float halfWidth = halfHeight * cam.aspect;

            
            x = max.x - min.x > halfWidth * 2f
                ? Mathf.Clamp(x, min.x + halfWidth, max.x - halfWidth)
                : (min.x + max.x) * 0.5f;
            y = max.y - min.y > halfHeight * 2f
                ? Mathf.Clamp(y, min.y + halfHeight, max.y - halfHeight)
                : (min.y + max.y) * 0.5f;
        }

        return new Vector3(x, y, transform.position.z);
    }
}
