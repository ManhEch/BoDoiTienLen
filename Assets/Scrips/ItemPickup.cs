using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public ItemData itemData; // Kéo cái file MatNa (ItemData) vào đây

    private void OnMouseDown() // Khi click chuột vào vật phẩm
    {
        // Gọi Manager để thêm đồ vào túi
        InventoryManager.Instance.AddItem(itemData);

        // Xóa vật phẩm trên sàn đi
        Destroy(gameObject);
    }
}