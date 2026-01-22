using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]
public class ItemData : ScriptableObject
{
    public string itemName;
    public Sprite icon;        // Hình ảnh hiển thị trong túi
    public GameObject prefab;  // Vật thể 3D khi ném ra đất hoặc cầm trên tay
    public ItemType itemType;  // Loại vật phẩm
}

public enum ItemType
{
    Consumable, // Máu, thức ăn (xài là mất)
    Equipment,  // Súng, mặt nạ (xài là đeo)
    Resource    // Nguyên liệu
}
//using UnityEngine;

//// Dòng này giúp tạo menu chuột phải để tạo vật phẩm nhanh
//[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]
//public class ItemData : ScriptableObject
//{
//    public string itemName; // Tên vật phẩm (Ví dụ: Kiếm, Táo)
//    public Sprite icon;     // Hình ảnh sẽ hiện trong túi
//    public GameObject model; // Mô hình 3D (để ném ra đất hoặc cầm tay)
//}