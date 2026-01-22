using UnityEngine;

public class MaskItem : MonoBehaviour
{
    private void OnMouseDown()
    {
        // Tìm nhân vật (giả sử nhân vật có tag là "Player")
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            // Gọi hàm "Cầm mặt nạ" bên script PlayerMovement
            player.GetComponent<PlayerMovement>().PickUpMask();

            // Xóa vật phẩm dưới đất đi
            Destroy(gameObject);
        }
    }
}