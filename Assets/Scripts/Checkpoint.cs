using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public int thuTu; // lưu số thứ tự của Checkpoint
    public QuanLyCheckpoint quanLy; // tham chiếu đến hệ thống quản lý Checkpoint

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // phát hiện đối tượng đi vào Checkpoint
    private void OnTriggerEnter(Collider vaCham)
    {
        // lấy Rigibody của đối tượng đi qua Checkpoint
        Rigidbody rbXe = vaCham.attachedRigidbody;

        // bỏ qua đối tượng không có Rigibody
        if (rbXe == null)
        {
            return;
        }

        // bỏ qua đối tượng không phải xe đua
        if (!rbXe.CompareTag("Xe Đua"))
        {
            return;
        }

        // tính hướng di chuyển của xe so với Checkpoint
        var huongChay = Vector3.Dot(rbXe.linearVelocity, transform.forward);

        // bỏ qua xe không di chuyển đúng chiều
        if (huongChay <= 0f)
        {
            return;
        }

        // bỏ qua nếu chưa có hệ thống quản lý Checkpoint
        if (quanLy == null)
        {
            return;
        }

        // gửi thông tin xe và số thứ tự Checkpoint
        quanLy.QuaCheckpoint(rbXe, thuTu);
    }
}
