using System;
using UnityEngine;

public class DieuKhienAI : MonoBehaviour
{
    public Rigidbody xe; // tham chiếu Rigibody của xe AI

    // tham chiếu WheelCollider của bốn bánh xe AI
    public WheelCollider banhTruocTrai;
    public WheelCollider banhTruocPhai;
    public WheelCollider banhSauTrai;
    public WheelCollider banhSauPhai;

    public float lucTruyenDong; // Mô-men xoắn truyền động tối đa của mỗi bánh dẫn động
    public float lucPhanh; // mô-men phanh tối đa áp dụng lên mỗi bánh xe được phanh
    public float gocLaiToiDa; // góc đánh lái tối đa của hai bánh trước
    public float tocDoToiDa; // tốc độ tối đa mục tiêu của xe AI (km/h)
    public Transform[] waypoint; // danh sách Waypoint dẫn đường cho xe AI
    public float khoangCachChuyen; // khoảng cách cho phép chuyển sang Waypoint tiếp theo
    public float khoangTocDoDieuChinh = 20f; // khoảng chênh lệch tốc độ để điều chỉnh ga và phanh (km/h)
    public QuanLyXuatPhat quanLyXuatPhat; // tham chiếu đến hệ thống quản lý xuất 

    // thông số điều chỉnh tốc độ khi vào cua
    public float tocDoVaoCua = 80f;
    public float gocCuaGiamTocToiDa = 60f;
    public float khoangCachGiamToc = 150f;

    private float tocDoHienTai; // lưu trữ tốc độ hiện tại của xe AI (km/h)
    private float tyLeGa; // tỷ lệ ga hiện tại của xe AI từ 0 đến 1
    private float tyLePhanh; // tỷ lệ phanh hiện tại của xe AI từ 0 đến 1
    private float gocLaiHienTai; // góc đánh lái hiện tại do AI tính toán
    private int chiSoWaypoint = 0; // chỉ số Waypoint mà xe AI đang hướng đến
    private float khoangCachHienTai; // khoảng cách hiện tại từ xe AI đến Waypoint mục tiêu
    private Vector3 huongDiChuyen;
    private float gocLechWaypoint;
    private float tocDoMucTieu; // tốc độ mà xe AI muốn đạt được (km/h)
    private float gocCuaPhiaTruoc;


    // xử lý vật lý của xe AI theo chu kỳ cố định
    private void FixedUpdate()
    {
        // giữ xe đứng yên nếu chưa có tham chiếu hệ thống xuất phát
        if (quanLyXuatPhat == null)
        {
            GiuXeDungYen();
            return;
        }

        // giữ xe AI đứng yên khi cuộc đua đang trong giai đoạn chuẩn bị
        if (!quanLyXuatPhat.LayTrangThaiChayDoiHinh() &&
            !quanLyXuatPhat.LayTrangThaiDua())
        {
            GiuXeDungYen();
            return;
        }

        // cập nhật tốc độ xe AI mỗi chu kỳ vật lý
        TinhTocDo();

        // cập nhật hướng, khoảng cách và góc lẹch đến Waypoint
        TinhHuongDiChuyen();

        // kiểm tra và tự động chuyển Waypoint
         ChuyenWaypoint();

        // cập nhật góc cua phía trước của xe AI
        TinhGocCuaPhiaTruoc();

        // cập nhật góc đánh lái của xe AI
        TinhGocLai();

        // điều khiển hai bánh trước theo góc đánh lái của AI
        DanhLai();

        // cập nhật tốc độ cần đạt trước khi tính ga và phanh
        TinhTocDoMucTieu();

        // cập nhật tỷ lệ ga và phanh của xe AI
        TinhGaPhanh();

        // áp dụng mô-men truyền động và mô-men phanh lên bánh xe
        TruyenDongVaPhanh();
    }

    // tính tốc độ hiện tại của xe AI
    public void TinhTocDo()
    {
        // lấy vận tốc Rigibody và chuyển đổi từ m/s sang km/h
        tocDoHienTai = xe.linearVelocity.magnitude * 3.6f;
    }

    // tính hướng di chuyển từ xe AI đến Waypoint mục tiêu
    public void TinhHuongDiChuyen()
    {
        // kiểm tra mảng Waypoint có dữ liệu
        if (waypoint == null || waypoint.Length == 0) return;

        // kiểm tra chỉ số Waypoint có hợp lệ
        if (chiSoWaypoint < 0 || chiSoWaypoint >= waypoint.Length) return;

        // kiểm tra Waypoint mục tiêu đã được gán
        if (waypoint[chiSoWaypoint] == null) return;

        // tính Vector hướng từ vị trí xe AI đến Waypoint
        huongDiChuyen = waypoint[chiSoWaypoint].position - transform.position;

        // chỉ xét hướng di chuyển trên mặt phẳng xz
        huongDiChuyen.y = 0f;

        // tính khoảng cách từ xe AI đến Waypoint trên mặt phẳng xz
        khoangCachHienTai = huongDiChuyen.magnitude;

        // chuẩn hóa Vector hướng để giữ hướng và đưa độ dài về 1
        huongDiChuyen = huongDiChuyen.normalized;

        // lấy hướng đầu xe trên mặt phẳng xz
        Vector3 huongDauXe = Vector3.ProjectOnPlane(transform.forward, Vector3.up);

        // tính góc lẹch có dấu giữa hướng đầu xe và Waypoint
        gocLechWaypoint = Vector3.SignedAngle(huongDauXe, huongDiChuyen, Vector3.up);
    }

    // tự động chuyển sang Waypoint tiếp theo
    public void ChuyenWaypoint()
    {
        if (waypoint == null || waypoint.Length == 0) return;

        if (chiSoWaypoint < 0 || chiSoWaypoint >= waypoint.Length) return;

        if (waypoint[chiSoWaypoint] == null) return;

        // chưa chuyển Waypoint nếu xe vẫn còn quá xa mục tiêu
        if (khoangCachHienTai > khoangCachChuyen) return;

        // tăng chỉ số Waypoint và quay về 0 khi đến cuối mảng
        chiSoWaypoint = (chiSoWaypoint + 1) % waypoint.Length;

        // cập nhật hướng di chuyển đến Waypoint mới
        TinhHuongDiChuyen();
    }

    // tính góc đánh lái phù hợp cho xe AI
    public void TinhGocLai()
    {
        // giới hạn góc đánh lái trong phạm vi cho phép
        gocLaiHienTai = Mathf.Clamp(gocLechWaypoint, -gocLaiToiDa, gocLaiToiDa);
    }

    // điều khiển góc xoay của hai bánh trước xe AI
    public void DanhLai()
    {
        // kiểm tra tham chiếu Wheel Collider của hai bánh trước
        if (banhSauTrai == null || banhTruocPhai == null) return;

        // áp dụng góc đánh lái lên hai bánh trước
        banhTruocTrai.steerAngle = gocLaiHienTai;
        banhTruocPhai.steerAngle = gocLaiHienTai;
    }

    // tính tỷ lệ ga và phanh dựa trên tốc độ xe AI
    public void TinhGaPhanh()
    {

        // tính chênh lẹch giữa tốc độ mục tiêu và tốc độ hiện tại
        float chenhLechTocDo = tocDoMucTieu - tocDoHienTai;

        // đảm bảo khoảng điều chỉnh lớn hơn 0
        float khoangDieuChinh = Mathf.Max(khoangTocDoDieuChinh, 0.01f);

        // tính tỷ lệ ga và giới hạn kết quả từ 0 đến 1
        tyLeGa = Mathf.Clamp01(chenhLechTocDo / khoangDieuChinh);

        // tính tỷ lệ phanh khi tốc độ hiện tại vượt tốc độ mục tiêu
        tyLePhanh = Mathf.Clamp01(-chenhLechTocDo / khoangDieuChinh);
    }

    // điều khiển ,ô-men truyền động và mô-men phanh của xe AI
    public void TruyenDongVaPhanh()
    {
        // kiểm tra tham chiếu Wheel Collider của bốn bánh xe
        if (banhTruocTrai == null || banhTruocPhai == null ||
            banhSauTrai == null || banhSauPhai == null) return;

        // tính mô-men truyền động dựa trên tỷ lệ ga
        float moMenTruyenDong = lucTruyenDong * tyLeGa;

        // truyền mô-men xuống hai bánh xe phía sau
        banhSauTrai.motorTorque = moMenTruyenDong;
        banhSauPhai.motorTorque = moMenTruyenDong;

        // tính mô-men phanh dựa trên tỷ lệ phanh
        float moMenPhanh = lucPhanh * tyLePhanh;

        // áp dụng mô-men phanh lên cả bốn bánh xe
        banhTruocTrai.brakeTorque = moMenPhanh;
        banhTruocPhai.brakeTorque = moMenPhanh;
        banhSauPhai.brakeTorque = moMenPhanh;
        banhSauTrai.brakeTorque = moMenPhanh;
    }

    // tính góc cua phía trước dựa trên ba Waypoint liên tiếp
    public void TinhGocCuaPhiaTruoc()
    {
        // đặt lại góc cua trước khi tính toán
        gocCuaPhiaTruoc = 0f;

        // kiểm tra số lượng Waypoint
        if (waypoint == null || waypoint.Length < 3) return;

        // kiểm tra chỉ số Waypoint hiện tại
        if (chiSoWaypoint < 0 || chiSoWaypoint >= waypoint.Length) return;

        // xác định chỉ số Waypoint trước
        int chiSoTruoc = (chiSoWaypoint - 1 + waypoint.Length) % waypoint.Length;

        // xác định chỉ số Waypoint tiếp theo
        int chiSoTiepTheo = (chiSoWaypoint + 1) % waypoint.Length;

        // kiểm tra tham chiếu của ba Waypoint liên tiếp
        if (waypoint[chiSoTruoc] == null ||
            waypoint[chiSoWaypoint] == null ||
            waypoint[chiSoTiepTheo] == null) return;

        // tính Vector hướng từ Waypoint trước đến Waypoint hiện tại
        Vector3 huongTruoc = waypoint[chiSoWaypoint].position - waypoint[chiSoTruoc].position;

        // tính Vector hướng từ Waypoint hiện tại đến Waypoint tiếp theo
        Vector3 huongSau = waypoint[chiSoTiepTheo].position - waypoint[chiSoWaypoint].position;

        // loại bỏ thành phần trục y để tính góc cua trên mặt phẳng xz
        huongTruoc.y = 0f;
        huongSau.y = 0f;

        // tính góc thay đổi hướng giữa 2 đoạn đường liên tiếp
        gocCuaPhiaTruoc = Vector3.Angle(huongTruoc, huongSau);
    }

    // tính tốc độ mục tiêu của AI dựa trên điều kiện đường đua
    public void TinhTocDoMucTieu()
    {
        // thiết lập tốc độ mục tiêu mặc định bằng tốc độ tối đa
        tocDoMucTieu = tocDoToiDa;

        // tính tỷ lệ giảm tốc dựa trên độ lớn của góc cua
        float tyLeGiamToc = Mathf.Clamp01(gocCuaPhiaTruoc / Mathf.Max(gocCuaGiamTocToiDa, 0.01f));

        // tính tốc độ mục tiêu tại khúc cua dựa trên tỷ lệ giảm tốc
        float tocDoTaiCua = Mathf.Lerp(tocDoToiDa, Mathf.Clamp(tocDoVaoCua, 0f, tocDoToiDa), tyLeGiamToc);

        // tính tỷ lệ giảm tốc dựa trên khoảng cách đến Waypoint mục tiêu
        float tyLeKhoangCach = 1f - Mathf.Clamp01(khoangCachHienTai / Mathf.Max(khoangCachGiamToc, 0.01f));

        // tính tốc độ cần đạt dựa trên khoảng cách đến khúc cua
        tocDoMucTieu = Mathf.Lerp(tocDoToiDa, tocDoTaiCua, tyLeKhoangCach);

        // tính tỷ lệ giảm tốc dựa trên góc lệch đầu xe
        float tyLeGiamTocTheoLai = Mathf.Clamp01(Mathf.Abs(gocLechWaypoint) / Mathf.Max(gocCuaGiamTocToiDa, 0.01f));

        // tính tốc độ cần đạt dựa trên góc lệch đầu xe
        float tocDoTheoLai = Mathf.Lerp(tocDoToiDa, Mathf.Clamp(tocDoVaoCua, 0f, tocDoToiDa), tyLeGiamTocTheoLai);

        // chọn tốc độ thấp nhất giữa 2 điều kiện giảm tốc
        tocDoMucTieu = Mathf.Min(tocDoMucTieu, tocDoTheoLai);

        // giới hạn tốc độ cần đạt của AI khi chạy đội hình
        if (quanLyXuatPhat.LayTrangThaiDua())
        {
            tocDoMucTieu = Mathf.Min(tocDoMucTieu, quanLyXuatPhat.tocDoXuatPhat);
        }

    }

    // giữ xe AI đứng yên trong giai đoạn chuẩn bị
    public void GiuXeDungYen()
    {
        // ngừng tăng ga và sử dụng tỷ lệ phanh tối đa
        tyLeGa = 0f;
        tyLePhanh = 1f;

        // đưa góc đánh lái về 0 khi xe đang chờ xuất phát
        gocLaiHienTai = 0f;

        // áp dụng góc đánh lái, truyền động và phanh khi xe đứng yên
        DanhLai();
        TruyenDongVaPhanh();


    }
}
