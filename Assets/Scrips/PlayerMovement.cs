using UnityEngine;
using System.Collections; // Cần thêm dòng này để dùng Coroutine

public class PlayerMovement : MonoBehaviour
{
    [Header("Cài đặt tốc độ")]
    public float walkSpeed = 20f;
    public float runSpeed = 40f;
    public float rotateSpeed = 10f;

    [Header("Mặt nạ")]
    public GameObject maskInHand; // Kéo mặt nạ ở TAY vào đây
    public GameObject maskOnFace; // Kéo mặt nạ ở MẶT vào đây
    public float delayTime = 0.5f; // Thời gian chờ tay đưa lên mặt (giây)

    // Trạng thái nội bộ
    private bool hasPickedUpMask = false; // Đã nhặt được mặt nạ chưa?
    private bool isMaskOnFace = false;    // Đang đeo trên mặt hay không?

    private Animator animator;
    private Vector3 movement;

    void Start()
    {
        animator = GetComponent<Animator>();

        // Đảm bảo lúc đầu game cả 2 đều ẩn
        if (maskInHand) maskInHand.SetActive(false);
        if (maskOnFace) maskOnFace.SetActive(false);
    }

    // Hàm này được gọi từ script MaskItem khi bấm vào vật phẩm
    public void PickUpMask()
    {
        hasPickedUpMask = true;
        maskInHand.SetActive(true); // Hiện mặt nạ ở tay lên
        Debug.Log("Đã nhặt mặt nạ! Bấm G để đeo.");
    }

    void Update()
    {
        // --- PHẦN DI CHUYỂN (GIỮ NGUYÊN) ---
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");
        bool isRunning = Input.GetKey(KeyCode.LeftShift);

        movement = new Vector3(moveX, 0f, moveZ).normalized;

        if (movement.magnitude > 0.1f)
        {
            float currentSpeed = isRunning ? runSpeed : walkSpeed;
            transform.Translate(movement * currentSpeed * Time.deltaTime, Space.World);
            Quaternion toRotation = Quaternion.LookRotation(movement, Vector3.up);
            transform.rotation = Quaternion.Lerp(transform.rotation, toRotation, rotateSpeed * Time.deltaTime);

            animator.SetBool("IsMoving", true);
            animator.SetBool("IsRunning", isRunning);
        }
        else
        {
            animator.SetBool("IsMoving", false);
            animator.SetBool("IsRunning", false);
        }

        // --- PHẦN ĐEO MẶT NẠ (PHÍM G) ---
        // Chỉ cho bấm G nếu đã nhặt mặt nạ (hasPickedUpMask = true)
        if (Input.GetKeyDown(KeyCode.G) && hasPickedUpMask)
        {
            if (!isMaskOnFace)
            {
                // Gọi quy trình đeo mặt nạ
                StartCoroutine(WearMaskProcess());
            }
            else
            {
                // Nếu muốn làm chức năng tháo ra thì viết ngược lại ở đây
                Debug.Log("Đang đeo rồi!");
            }
        }
    }

    // Coroutine: Giúp xử lý độ trễ thời gian
    IEnumerator WearMaskProcess()
    {
        // 1. Chạy Animation đưa tay lên
        animator.SetTrigger("EquipMask");

        // 2. Chờ một chút để tay kịp đưa lên mặt (bạn chỉnh số delayTime ở Inspector)
        yield return new WaitForSeconds(delayTime);

        // 3. TRÁO HÀNG: Tắt ở tay, Bật ở mặt
        maskInHand.SetActive(false);
        maskOnFace.SetActive(true);

        isMaskOnFace = true;
    }
}