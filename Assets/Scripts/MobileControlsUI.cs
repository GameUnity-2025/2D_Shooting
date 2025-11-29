using UnityEngine;

public class MobileControlsUI : MonoBehaviour
{
    public static MobileControlsUI Instance;

    [Header("Trạng thái nút bấm")]
    public bool moveLeft;
    public bool moveRight;
    public bool jumpPressed;
    public bool shootPressed;
    public bool crouchHeld;

    private GameObject player;

    private void Awake()
    {
        // Singleton an toàn: tránh duplicate khi reload scene
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); // giữ qua các scene
    }

    // --- DI CHUYỂN ---
    public void OnMoveLeftDown() => moveLeft = true;
    public void OnMoveLeftUp() => moveLeft = false;

    public void OnMoveRightDown() => moveRight = true;
    public void OnMoveRightUp() => moveRight = false;

    // --- NHẢY (1 lần) ---
    public void OnJumpDown() => jumpPressed = true;

    // --- BẮN (1 lần) ---
    public void OnShootDown() => shootPressed = true;

    // --- NGỒI (giữ để ngồi, thả để đứng) ---
    public void OnCrouchDown() => crouchHeld = true;
    public void OnCrouchUp() => crouchHeld = false;

    private void LateUpdate()
    {
        // Chỉ reset những input nhấn 1 lần
        if (jumpPressed)
            jumpPressed = false;

        if (shootPressed)
            shootPressed = false;

        // Không reset crouchHeld, vì cần giữ để ngồi
    }

    // --- Gán Player mới ---
    public void SetPlayer(GameObject newPlayer)
    {
        player = newPlayer;
    }

    // Nếu muốn, có thể thêm hàm trả về Player hiện tại
    public GameObject GetPlayer()
    {
        return player;
    }
}
