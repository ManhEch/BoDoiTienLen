using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Cài đặt Mục tiêu")]
    public Transform target; // Kéo thả nhân vật (Player) vào đây

    [Header("Cài đặt Camera")]
    public float smoothSpeed = 0.125f; // Tốc độ bám theo (0.1 -> 1), càng nhỏ càng mượt
    public Vector3 offset; // Khoảng cách giữa Camera và Nhân vật (X, Y, Z)

    // Sử dụng LateUpdate để đảm bảo nhân vật đã di chuyển xong rồi Camera mới đi theo
    // Tránh hiện tượng camera bị rung (jitters)
    void LateUpdate()
    {
        if (target == null)
            return;

        // Tính toán vị trí mong muốn của Camera
        Vector3 desiredPosition = target.position + offset;

        // Dùng Lerp để làm mượt chuyển động từ vị trí hiện tại sang vị trí mong muốn
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        // Gán vị trí mới cho Camera
        transform.position = smoothedPosition;

        // (Tùy chọn) Luôn nhìn về phía nhân vật
        // Nếu bạn muốn camera luôn xoay để nhìn vào đầu nhân vật thì bỏ comment dòng dưới:
        // transform.LookAt(target);
    }
}