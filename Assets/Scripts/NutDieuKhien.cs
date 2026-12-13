using UnityEngine;
using UnityEngine.EventSystems; // sử dụng hệ thống xử lý sự kiện nhấn và thả nút

// kế thừa MonoBehaviour và triển khai 2 giao diện xử lý nhấn và thả nút
public class NutDieuKhien : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private bool dangNhan = false; // lưu trạng thái người chơi có đang nhấn giữ nút hay không?
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // xử lý khi người chơi bắt đầu nhấn nút
    public void OnPointerDown(PointerEventData eventData)
    {
        // đánh dấu nút đang được nhấn
        dangNhan = true;
    }

    // xử lý khi người chơi thả nút
    public void OnPointerUp(PointerEventData eventData)
    {
        // đánh dấu nút không còn được nhấn
        dangNhan = false;

    }

    // đặt lại trạng thái khi nút bị vô hiệu hóa
    private void OnDisable()
    {
        // ngăn tình trạng bị kẹt trạng thái nhấn giữ
        dangNhan = false;
    }

    // cung cấp trạng thái nhấn giữ cho Script khác
    public bool LayTrangThai()
    {
        // trả về trạng thái hiện tại của nút
        return dangNhan;
    }
}
