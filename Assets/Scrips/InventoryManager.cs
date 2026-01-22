using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance; // Để gọi từ script khác dễ dàng

    [Header("Cài đặt UI")]
    // Kéo tất cả các cái hình "Icon" (cái con bên trong Slot) vào danh sách này
    public List<Image> slotIcons = new List<Image>();

    [Header("Dữ liệu kho đồ")]
    // Danh sách chứa các ItemData đang sở hữu
    public List<ItemData> myItems = new List<ItemData>();

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateUI(); // Vẽ lại giao diện ngay khi vào game
    }

    // Hàm thêm đồ vào túi
    public void AddItem(ItemData newItem)
    {
        // Kiểm tra xem túi còn chỗ không (ví dụ chỉ có 7 ô)
        if (myItems.Count < slotIcons.Count)
        {
            myItems.Add(newItem); // Thêm vào danh sách dữ liệu
            UpdateUI(); // Cập nhật lại hình ảnh
        }
        else
        {
            Debug.Log("Túi đầy rồi!");
        }
    }

    // Hàm vẽ hình ảnh lên các ô
    public void UpdateUI()
    {
        // Chạy vòng lặp qua tất cả các ô UI
        for (int i = 0; i < slotIcons.Count; i++)
        {
            if (i < myItems.Count)
            {
                // Nếu ô này có dữ liệu -> Hiện hình lên
                slotIcons[i].sprite = myItems[i].icon;
                slotIcons[i].enabled = true; // Bật cái hình lên
            }
            else
            {
                // Nếu ô này trống -> Tắt hình đi
                //slotIcons[i].enabled = false;
            }
        }
    }
}