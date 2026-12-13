using UnityEngine;
using System.Collections.Generic; // hỗ trợ sử dụng Dictionary

public class QuanLyCheckpoint : MonoBehaviour
{
    public int tongCheckpoint = 7; // tổng số Checkpoint cần đi qua, không tính vạch đích
    public QuanLyVongDua quanLyVong; // tham chiếu đến hệ thống quản lý vòng đua
    public QuanLyXuatPhat quanLyXuatPhat; // tham chiếu đến hệ thống xuất phát

    // lưu tiến độ Checkpoint riêng của từng xe
    private Dictionary<Rigidbody, int> tienDo = new Dictionary<Rigidbody, int>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    // tiếp nhận thông tin xe đi qua Checkpoint
    public void QuaCheckpoint(Rigidbody xe, int thuTu)
    {
        // kiểm tra tham chiếu hệ thống xuất
        if (quanLyXuatPhat == null)
        {
            return;
        }

        // chỉ ghi nhận Checkpoint khi cuộc đua đã bắt đầu
        if (!quanLyXuatPhat.LayTrangThaiDua())
        {
            return;
        }

        // kiểm tra xe chưa có dữ liệu tiến độ
        if (!tienDo.ContainsKey(xe))
        {
            // khởi tạo tiến độ ban đầu cho xe mới
            tienDo.Add(xe, 0);
        }

        // lấy số thứ tự Checkpoint hiện tại của xe
        var hienTai = tienDo[xe];

        // xác định số thứ tự Checkpoint tiếp theo
        var tiepTheo = hienTai + 1;

        // chuyển về vạch đích khi đã qua Checkpoint cuối cùng
        if (tiepTheo > tongCheckpoint)
        {
            tiepTheo = 0;
        }

        // bỏ qua Checkpoint không đúng thứ tự
        if (thuTu != tiepTheo)
        {
            return;
        }

        // cập nhật tiến độ Checkpoint mới của xe
        tienDo[xe] = thuTu;

        // kiểm tra Checkpoint được ghi nhận
        Debug.Log(xe.name + " | Checkpoint hợp lệ: " + thuTu);

        // kiểm tra xe đã vượt qua vạch đích hợp lệ
        if (thuTu == 0)
        {
            // thông báo xe hoàn thành vỏng đua
            Debug.Log(xe.name + " đã hoàn thành 1 vòng đua");

            // bỏ qua gửi dữ liệu  nếu chưa có hệ thống quản lý vòng đua
            if (quanLyVong == null)
            {
                return;
            }

            // gửi thông tin xe hoàn thành vòng đua hợp lệ
            quanLyVong.HoanThanhVong(xe);

            
        }
    }

    // 
    public int LayTienDo(Rigidbody xe)
    {
        // trả về tiến độ ban đầu nếu xe chưa có dữ liệu
        if (!tienDo.ContainsKey(xe)) return 0;

        // trả về tiến độ Checkpoint hiện tại của xe
        return tienDo[xe];
    }
}
