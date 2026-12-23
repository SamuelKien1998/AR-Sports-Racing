using UnityEngine;

public class DiemKiemTraOnline : MonoBehaviour
{
    // phân loại điểm kiểm tra trên đường đua
    public enum LoaiDiem
    {
        DiemGiua,
        VachDich
    }

    // lựa chọn chức năng của điểm kiểm tra
    [SerializeField] private LoaiDiem loaiDiem;

    // kiểm tra khi xe đi vào vùng Trigger
    private void OnTriggerEnter(Collider other)
    {
        // lấy Rigibody của xe
        Rigidbody rb = other.attachedRigidbody;

        // bỏ qua đối tượng không có Rigibody
        if (rb == null) return;

        // tìm hệ thống quản lý xe Online
        QuanLyXeOnline xe = rb.GetComponentInParent<QuanLyXeOnline>();

        // bỏ qua xe Offline và đối tượng không hợp lệ
        if (xe == null || xe.Object == null || !xe.Object.IsValid) return;

        // chỉ Host được xử lý
        if (!xe.HasStateAuthority) return;

        // kiêm tra hướng di chuyển của xe
        float huongDi = Vector3.Dot(rb.linearVelocity, transform.forward);

        // bỏ qua xe đứng yên hoặc chạy ngược chiều
        if (huongDi <= 0f) return;

        // xử lý theo loại điểm kiểm tra
        switch (loaiDiem)
        {
            case LoaiDiem.DiemGiua:
                xe.QuaDiemGiua();
                break;
            case LoaiDiem.VachDich:
                xe.QuaVachDich();
                break;
        }
    }
}
