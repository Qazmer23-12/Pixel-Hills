using UnityEngine;

[RequireComponent(typeof(PlayerController2D))]
public class PlayerAnimator : MonoBehaviour
{
    [SerializeField] private SpriteFrameAnimator animator;

    private PlayerController2D controller;

    private void Awake()
    {
        controller = GetComponent<PlayerController2D>();
        if (animator == null)
            animator = GetComponentInChildren<SpriteFrameAnimator>();
    }

    private float airTime;

    private void Update()
    {
        if (animator == null) return;

        if (controller.IsGrounded || controller.IsClimbing) airTime = 0f;
        else airTime += Time.deltaTime;

        string clip;
        if (controller.IsHanging) clip = "Hang";
        else if (controller.IsClimbing) clip = Mathf.Abs(controller.Velocity.y) > 0.05f ? "Climb" : "Idle";
        else if (airTime > 0.1f || (!controller.IsGrounded && controller.Velocity.y > 3f)) clip = "Jump";
        else if (Mathf.Abs(controller.Velocity.x) > 0.1f) clip = "Run";
        else clip = "Idle";

        if (!animator.HasClip(clip)) clip = "Idle";
        animator.Play(clip);
    }
}