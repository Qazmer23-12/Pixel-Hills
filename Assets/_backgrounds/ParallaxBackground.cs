using UnityEngine;
using System;

[DefaultExecutionOrder(100)]
public class ParallaxBackground : MonoBehaviour
{
    [Serializable]
    public class Layer
    {
        public Transform layerTransform;
        [Range(0f, 1f)] public float parallaxX = 0.5f;
        [Range(0f, 1f)] public float parallaxY = 0f;
        public bool repeatHorizontally = true;

        [HideInInspector] public Vector3 startPosition;
        [HideInInspector] public float tileWidth;
    }

    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Layer[] layers;

    private Vector3 cameraStartPosition;

    private void Start()
    {
        if(cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        if(cameraTransform == null)
        {
            Debug.LogWarning("ParallaxBackground: no camera found.", this);
            enabled = false;
            return;
        }

        cameraStartPosition = cameraTransform.position;

        foreach(var layer in layers)
        {
            if (layer.layerTransform == null) continue;

            layer.startPosition = layer.layerTransform.position;

            if (layer.repeatHorizontally)
            {
                var sr = layer.layerTransform.GetComponent<SpriteRenderer>();
                if (sr != null && sr.sprite != null)
                    layer.tileWidth = sr.sprite.bounds.size.x * Mathf.Abs(layer.layerTransform.lossyScale.x);
                else
                    layer.repeatHorizontally = false;
            }
        }
    }

    private void LateUpdate()
    {
        Vector3 camPos = cameraTransform.position;
        Vector3 camDelta = camPos - cameraStartPosition;

        foreach( var layer in layers)
        {
            if(layer.layerTransform == null) continue;

            float x = layer.startPosition.x + camDelta.x * layer.parallaxX;
            float y = layer.startPosition.y + camDelta.y * layer.parallaxY;

            if(layer.repeatHorizontally && layer.tileWidth > 0f)
            {
                float offset = camPos.x - x;
                x += Mathf.Round(offset / layer.tileWidth) * layer.tileWidth;
            }

            layer.layerTransform.position = new Vector3(x, y, layer.startPosition.z);
        }
    }
}
