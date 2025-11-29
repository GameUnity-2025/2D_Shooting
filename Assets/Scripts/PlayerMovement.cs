using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public CharacterController2D controller;
    public Animator animator;
    public float runSpeed = 40f;

    private float horizontalMove = 0f;
    private bool jump = false;
    private bool crouch = false;

    void Update()
    {
        float horizontal = 0f;
        bool jumpPressed = false;

        // --- MOBILE INPUT ---
        if (MobileControlsUI.Instance != null)
        {
            // Di chuyển trái / phải
            if (MobileControlsUI.Instance.moveRight)
                horizontal = 1f;
            else if (MobileControlsUI.Instance.moveLeft)
                horizontal = -1f;

            // Nhảy
            if (MobileControlsUI.Instance.jumpPressed)
                jumpPressed = true;

            // Ngồi
            crouch = MobileControlsUI.Instance.crouchHeld;
        }

        // --- PC INPUT ---
#if UNITY_EDITOR || UNITY_STANDALONE
        if (horizontal == 0)
            horizontal = Input.GetAxisRaw("Horizontal");

        if (Input.GetButtonDown("Jump"))
            jumpPressed = true;

        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            crouch = true;
        else if (!MobileControlsUI.Instance) // chỉ reset nếu không có cảm ứng
            crouch = false;
#endif

        // Áp dụng tốc độ di chuyển
        horizontalMove = horizontal * runSpeed;

        // Ghi nhận nhảy
        if (jumpPressed)
        {
            jump = true;
            animator.SetBool("IsJumping", true); // ✅ thêm dòng này
        }

        // Cập nhật Animator
        animator.SetFloat("Speed", Mathf.Abs(horizontal));
        animator.SetBool("IsCrouching", crouch);
    }


    public void OnLanding()
    {
        animator.SetBool("IsJumping", false);
    }
    public void SetCrouching(bool isCrouching)
    {
        animator.SetBool("IsCrouching", isCrouching);
    }


    void FixedUpdate()
    {
        // Truyền vào CharacterController2D
        controller.Move(horizontalMove * Time.fixedDeltaTime, crouch, jump);

        // Reset nhảy để tránh nhảy liên tục
        jump = false;
    }
}
