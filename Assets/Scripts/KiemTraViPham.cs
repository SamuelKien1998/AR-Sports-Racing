using UnityEngine;

public class KiemTraViPham : MonoBehaviour
{
    public QuanLyHUD hud; // tham chiếu hệ thống quản lý giao diện HUD  
    public float khoangCach = 3f; // khoảng cách tối đa kiểm tra mặt đường
    public QuanLyCheckpoint quanLyCheckpoint; // tham chiếu hệ thống quản lý Checkpoint
    public Rigidbody xe; // tham chiếu thành phần vật lý của xe
    public Transform[] waypoint; // tham chiếu các điểm định hướng đường đua
    public int[] checkpointDoan; // lưu khu vực Checkpoint của từng đoạn Waypoint
    public float tocDoToiThieu = 3f; // tốc độ tối thiểu để kiểm tra chạy ngược chiều
    public QuanLyXuatPhat quanLyXuatPhat; // tham chiếu hệ thống quản lý xuất phát
    public QuanLyVongDua quanLyVong; // tham chiếu hệ thống quản lý vòng đua

    // ngưỡng tích vô hướng để xác định chạy ngược chiều
    [Range(-1f, 0f)] public float nguongNguocChieu = -0.5f;
    [Min(0.1f)] public float thoiGianXacNhan = 1.5f; // thời gian tối thiểu để xác nhận chạy ngược chiều


    private bool ngoaiDuong = false; 
    private Vector3 huongDuong; // lưu hướng di chuyển hợp lệ của đường đua
    private int doanGanNhat = -1; // lưu chỉ số đoạn Waypoint gần xe nhất
    private float thoiGianNguocChieu = 0f; // lưu thời gian chạy ngược chiều liên tục

    // Update is called once per frame
    void Update()
    {
        // kiểm tra tham chiếu hệ thống HUD hợp lệ
        if (hud == null) return;

        // kiểm tra các tham chiếu quản lý cuộc đua
        if (quanLyXuatPhat == null || quanLyVong == null || xe == null)
        {
            hud.viPham = QuanLyHUD.LoaiViPham.Khong;
            thoiGianNguocChieu = 0f;
            return;
        }

        // lấy trạng thái bắt đầu cuộc đua
        var daBatDau = quanLyXuatPhat.LayTrangThaiDua();

        // kiểm tra xe đã hoàn thành cuộc đua
        var daHoanThanh = quanLyVong.LaySoVong(xe) >= quanLyVong.tongVong;

        // kiểm tra xe không trong giai đoạn thi đấu
        if (!daBatDau || daHoanThanh)
        {
            // ẩn cảnh báo vi phạm
            hud.viPham = QuanLyHUD.LoaiViPham.Khong;

            // đặt lại thời gian vi phạm khi không thi đấu
            thoiGianNguocChieu = 0f;

            // dừng kiểm tra vi phạm
            return;
        }

        // xác định điểm bắt đầu của tia kiểm tra
        Vector3 diemBatDau = transform.position + Vector3.up;

        // phát tia kiểm tra mặt đường bên dưới xe
        var cham = Physics.Raycast(diemBatDau, Vector3.down, out RaycastHit ketQua, khoangCach, LayerMask.GetMask("Vật Cản Camera"), QueryTriggerInteraction.Ignore);

        // xác định trạng thái xe ngoài đường
        ngoaiDuong = !cham || !ketQua.collider.CompareTag("Mặt Đường");

        // cập nhật hướng đường theo vị trí hiện tại của xe
        XacDinhHuongDuong();

        Debug.DrawRay(transform.position + Vector3.up * 3f, huongDuong * 50f, Color.green);

        // lấy Vector vận tốc hiện tại của xe
        Vector3 vanToc = xe.linearVelocity;

        // loại bỏ vận tốc theo phương thẳng đứng
        vanToc.y = 0f;

        // tính bình phương tốc độ di chuyển theo phương ngang
        var tocDoBinhPhuong = vanToc.sqrMagnitude;

        // kiểm tra xe có đạt tốc độ tối thiểu hay không?
        var duTocDo = tocDoBinhPhuong >= tocDoToiThieu * tocDoToiThieu;

        // sao chép Vector hướng đường để xử lý trên mặt phẳng xz
        Vector3 huongDuongXZ = huongDuong;

        // loại bỏ thành phần y của Vector huongDuongXZ
        huongDuongXZ.y = 0f;

        // kiểm tra tính hợp lệ của hướng đường
        var huongHopLe = doanGanNhat >= 0 && huongDuongXZ.sqrMagnitude > 0.0001f;

        // chuẩn hóa Vecyor hướng đường trên mặt phẳng XZ
        huongDuongXZ = huongDuongXZ.normalized;

        // chuẩn hóa Vector hướng di chuyển của xe
        Vector3 huongDiChuyen = vanToc.normalized;

        // tính mức độ cùng hướng giữa xe và đường đua
        var doCungHuong = Vector3.Dot(huongDiChuyen, huongDuongXZ);

        // xác định xe đang di chuyển ngược chiều
        var nguocChieu = duTocDo && huongHopLe & doCungHuong <= nguongNguocChieu;

        // kiểm tra xe ngược chiều trên đường đua
        if (nguocChieu && !ngoaiDuong)
        {
            // cộng dồn thời gian chạy ngược chiều
            thoiGianNguocChieu += Time.deltaTime;
        }

        else
        {
            // đặt lại thời gian khi không đủ điều kiện chạy ngược chiều
            thoiGianNguocChieu = 0f;
        }

        // xác nhận vi phạm khi đủ thời gian chạy ngược chiều
        var saiHuong = thoiGianNguocChieu >= thoiGianXacNhan;

        // cập nhật trạng thái vi phạm vào HUD
        hud.viPham = ngoaiDuong ? QuanLyHUD.LoaiViPham.NgoaiDuong : QuanLyHUD.LoaiViPham.Khong;

        // cập nhật cảnh báo, ưu tiên vi phạm người đường
        hud.viPham = ngoaiDuong ? QuanLyHUD.LoaiViPham.NgoaiDuong : saiHuong ? QuanLyHUD.LoaiViPham.NguocChieu : QuanLyHUD.LoaiViPham.Khong;
    }

    // xác định hướng di chuyển hợp lệ của đường đua
    public void XacDinhHuongDuong()
    {
        // đặt lại chỉ số đoạn đường gần nhất trước khi tìm kiếm
        doanGanNhat = -1;

        // đặt lại Vector hướng đường
        huongDuong = Vector3.zero;

        // kiểm tra danh sách Waypoint hợp lệ
        if (waypoint == null || waypoint.Length < 2) return;

        // kiểm tra tính đồng bộ của 2 mảng
        if (checkpointDoan == null || checkpointDoan.Length != waypoint.Length) return;

        // kiểm tra tham chiếu quản lý Checkpoint và xe
        if (quanLyCheckpoint == null || xe == null) return;

        // lấy tiến độ Checkpoint hiện tại của xe
        var checkpointHienTai = quanLyCheckpoint.LayTienDo(xe);

        // xác định Checkpoint trước đó
        var checkpointTruoc = checkpointHienTai == 0 ? quanLyCheckpoint.tongCheckpoint : checkpointHienTai - 1;

        // khởi tạo khoảng cách nhỏ nhất để so sánh
        var khoangCachNhoNhat = float.MaxValue;

        

        // duyệt qua tất cả các đoạn Waypoint của đường đua
        for (int i = 0; i < waypoint.Length; i++)
        {
            // xác định chỉ số Waypoint tiếp theo
            var tiepTheo = (i + 1) % waypoint.Length;

            // bỏ qua đoạn Waypoint không hợp lệ
            if (waypoint[i] == null || waypoint[tiepTheo] == null) continue;

            // lấy khu vực Checkpoint của đoạn đường
            var checkpointKhuVuc = checkpointDoan[i];

            // bỏ qua đoạn đường ngoài khu vực Checkpoint cho phép
            if (checkpointKhuVuc != checkpointHienTai && checkpointKhuVuc != checkpointTruoc) continue;

            // lấy vị trí bắt đầu của đoạn đường
            Vector3 diemDau = waypoint[i].position;

            // lấy vị trí kết thúc của đoạn đường
            Vector3 diemCuoi = waypoint[tiepTheo].position;

            // tính Vector hướng của đoạn đường
            Vector3 huongDoan = diemCuoi - diemDau;

            // tính bình phương độ dài đoạn đường
            var doDaiBinhPhuong = huongDoan.sqrMagnitude;

            // bỏ qua đoạn đường quá ngắn hoặc trùng vị trí
            if (doDaiBinhPhuong < 0.0001f) continue;

            // tính Vector từ điểm đầu đoạn đường đến xe
            Vector3 huongXe = transform.position - diemDau;

            // tính hệ số hình chiếu của xe lên đường thẳng AB
            var t = Vector3.Dot(huongXe, huongDoan) / doDaiBinhPhuong;

            // giới hạn hệ số hình chiếu trong đoạn đường
            t = Mathf.Clamp01(t);

            // tính tọa độ điểm gần xe nhất trên đoạn đường
            Vector3 diemGanNhat = diemDau + huongDoan * t;

            // tính bình phương khoảng cách từ xe đến đoạn đường
            var khoangCachDoan = (transform.position - diemGanNhat).sqrMagnitude;

            // kiểm tra đoạn đường hiện tại có gần xe hơn đoạn trước đó hay không?
            if (khoangCachDoan < khoangCachNhoNhat)
            {
                // cập nhật bình phương khoảng cách nhỏ nhất
                khoangCachNhoNhat = khoangCachDoan;

                // lưu chỉ số đoạn đường gần xe nhất
                doanGanNhat = i;

                // lưu hướng chuẩn hóa của đoạn đường gần xe nhất
                huongDuong = huongDoan.normalized;
            }
        }
    }
}
