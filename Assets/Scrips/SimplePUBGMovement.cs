using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class SimplePUBGMovement : MonoBehaviour
{
    [Header("Tốc độ Di chuyển")]
    public float walkSpeed = 5f;  // Tốc độ đi bộ thường
    public float runSpeed = 10f;  // Tốc độ khi giữ Shift (Chạy nhanh)
    public float gravity = -9.81f; // Trọng lực để giữ nhân vật bám đất

    [Header("Cài đặt Camera")]
    public Transform cameraTransform; // Kéo Main Camera vào đây
    public float mouseSensitivity = 2f;
    public float lookXLimit = 80f; // Giới hạn nhìn lên/xuống

    // Biến nội bộ
    private CharacterController characterController;
    private Vector3 velocity;
    private float rotationX = 0f;

    void Start()
    {
        characterController = GetComponent<CharacterController>();

        // Ẩn chuột khi chơi
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // 1. XỬ LÝ CAMERA (Nhìn)
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);

        cameraTransform.localRotation = Quaternion.Euler(rotationX, 0f, 0f); // Xoay camera lên xuống
        transform.Rotate(Vector3.up * mouseX); // Xoay người trái phải

        // 2. XỬ LÝ DI CHUYỂN
        // Đặt lại trọng lực khi chạm đất để không bị trôi
        if (characterController.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        float x = Input.GetAxis("Horizontal"); // Phím A, D
        float z = Input.GetAxis("Vertical");   // Phím W, S

        // Kiểm tra: Nếu giữ Shift thì dùng tốc độ Chạy, ngược lại là đi bộ
        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;

        // Tính toán hướng di chuyển
        Vector3 move = transform.right * x + transform.forward * z;

        // Thực hiện di chuyển
        characterController.Move(move * currentSpeed * Time.deltaTime);

        // Áp dụng trọng lực (để nhân vật luôn dính xuống sàn)
        velocity.y += gravity * Time.deltaTime;
        characterController.Move(velocity * Time.deltaTime);
    }
}