using UnityEngine;
using System;

[Serializable]
public class FrameClip
{
    public string name = "Idle";
    public Sprite[] frames;
    public float framesPerSecond = 8f;
    public bool loop = true;
}
public class SpriteFrameAnimator : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private FrameClip[] clips;

    private FrameClip current;
    public bool Paused { get; set; }
    private float time;

    private void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public bool HasClip(string clipName)
    {
        return FindClip(clipName) != null;
    }

    public bool Play(string clipName)
    {
        if(current != null && current.name == clipName)
            return true;

        FrameClip clip = FindClip(clipName);
        if(clip == null)
            return false;

        current = clip;
        time = 0f;
        ShowFrame(0);
        return true;
    }

    private void Update()
    {
        if (Paused) return;
        if (current == null || spriteRenderer == null) return;

        time += Time.deltaTime;
        int index = (int)(time * current.framesPerSecond);
        index = current.loop
            ? index % current.frames.Length
            : Mathf.Min(index, current.frames.Length - 1);
        
        ShowFrame(index);
    }

    private void ShowFrame(int index)
    {
        if(spriteRenderer != null && current != null)
            spriteRenderer.sprite = current.frames[index];
    }

    private FrameClip FindClip(string clipName)
    {
        if(clips == null) return null;

        foreach(var clip in clips)
        {
            if(clip.name == clipName && clip.frames != null && clip.frames.Length > 0)
                return clip;
        }

        return null;
    }
}
