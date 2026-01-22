using UnityEngine;

public class TPSCameraCollision : MonoBehaviour
{
    [Header("Mục tiêu")]
    public Transform target; // Kéo nhân vật vào đây

    [Header("Cài đặt Góc nhìn")]
    public float mouseSensitivity = 2.0f;
    public float dstFromTarget = 3.0f; // Khoảng cách mặc định
    public Vector2 pitchMinMax = new Vector2(-40, 85); // Giới hạn nhìn lên/xuống

    [Header("Cài đặt Vị trí (Offset)")]
    public float targetHeight = 1.7f; // Độ cao điểm nhìn (ngang cổ/đầu nhân vật)
    public float shoulderOffset = 0.4f; // Lệch sang phải (như PUBG)

    [Header("Xử lý va chạm tường")]
    public LayerMask collisionLayer; // Lớp các vật thể camera sẽ va chạm (Tường, Đất...)
    public float collisionCushion = 0.2f; // Khoảng đệm để camera không bị cắt vào vật thể
    public float smoothTime = 0.1f; // Độ mượt khi camera di chuyển

    // Biến nội bộ
    private float yaw;
    private float pitch;
    private Vector3 currentSmoothVelocity;
    private Vector3 currentRotationSmoothVelocity;

    void Start()
    {
        // Khóa chuột và ẩn chuột
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Lấy góc quay hiện tại
        yaw = transform.eulerAngles.y;
        pitch = transform.eulerAngles.x;
    }

    void LateUpdate()
    {
        if (target == null) return;

        // 1. Xử lý Input chuột
        yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, pitchMinMax.x, pitchMinMax.y);

        // 2. Tính toán vị trí mong muốn (Chưa xử lý va chạm)
        Vector3 targetPos = target.position + Vector3.up * targetHeight; // Điểm gốc (đầu nhân vật)

        // Tính góc quay
        Vector3 currentRotation = new Vector3(pitch, yaw);

        // Chuyển đổi góc quay thành hướng vector
        Quaternion rotation = Quaternion.Euler(currentRotation);

        // Tính vị trí camera dựa trên khoảng cách và độ lệch vai
        // Vector3.right * shoulderOffset tạo hiệu ứng lệch vai
        Vector3 direction = rotation * -Vector3.forward;
        Vector3 finalPos = targetPos + direction * dstFromTarget + (rotation * Vector3.right * shoulderOffset);

        // 3. XỬ LÝ VA CHẠM (Quan trọng nhất)
        // Bắn tia từ nhân vật về phía camera xem có trúng tường không
        RaycastHit hit;
        // Vector hướng từ nhân vật đến camera
        Vector3 dirToCam = finalPos - targetPos;

        // Dùng SphereCast thay vì Raycast để tia có độ dày (tránh camera chui lọt khe nhỏ)
        if (Physics.SphereCast(targetPos, 0.2f, dirToCam.normalized, out hit, dstFromTarget, collisionLayer))
        {
            // Nếu trúng tường, đặt camera ngay tại điểm va chạm (trừ đi 1 chút đệm)
            float hitDistance = hit.distance - collisionCushion;

            // Đảm bảo không quá gần nhân vật
            hitDistance = Mathf.Clamp(hitDistance, 0.5f, dstFromTarget);

            // Tính lại vị trí mới sát tường
            finalPos = targetPos + (dirToCam.normalized * hitDistance);
        }

        // 4. Áp dụng vào Camera
        transform.position = Vector3.SmoothDamp(transform.position, finalPos, ref currentSmoothVelocity, smoothTime);
        transform.rotation = rotation;
    }
}