using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;
using Fusion;
using System.Collections.Generic;

public class GiaoDienKetQuaOnline : MonoBehaviour
{
    [Header("Hiệu ứng Timeline")]
    [SerializeField] private PlayableDirector timelineKetQua;

    [Header("Giao diện kết quả")]
    [SerializeField] private CanvasGroup giaoDienKetQua;

    // danh sách 6 hàng kết quả
    [SerializeField] private HangKetQuaOnline[] danhSachHang = new HangKetQuaOnline[6];

    [Header("Nút chức năng")]
    [SerializeField] private Button nutDuaLai;
    [SerializeField] private Button nutVePhongCho;
    [SerializeField] private Button nutRoiPhong;

    [Header("Thời gian hiệu ứng")]
    [SerializeField] private float thoiDiemNoiBat = 4.5f;

    // lưu hàng kết quả của người chơi hiện tại
    private HangKetQuaOnline hangCaNhan;

    // kiểm tra bảng kết quả đã được hiện thị
    private bool daHienKetQua;

    // kiểm tra hàng cá nhân đã được làm nổi bật
    private bool daNoiBat;

    // kiểm tra các nút đã được mở khóa
    private bool daMoKhoaNut;

    // hàng kết quả đang được lựa chọn
    private HangKetQuaOnline hangDangChon;


    // thiết lập trạng thái tương tác của các nút chức năng
    private void DatTrangThaiNut(bool choPhep)
    {
        // thiết lập nút đua lại
        if (nutDuaLai != null)
            nutDuaLai.interactable = choPhep;

        // thiết lập nút về phòng chờ
        if (nutVePhongCho != null)
            nutVePhongCho.interactable = choPhep;

        // thiết lập nút rời phòng
        if (nutRoiPhong != null)
            nutRoiPhong.interactable = choPhep;

        // lưu trạng thái hiện tại của các nút
        daMoKhoaNut = choPhep;
    }

    // ẩn toàn bộ hàng kết quả trước khi cập nhật dữ liêu
    private void AnTatCaHang()
    {
        // duyệt qua từng hàng trong danh sách
        foreach (HangKetQuaOnline hang in danhSachHang)
        {
            // bỏ qua hàng chưa được gán
            if (hang == null) continue;

            // ẩn hàng kết quả
            hang.AnKetQua();
        }

        // xóa tham chiếu hàng cá nhân của cuộc đua trước
        hangCaNhan = null;
    }

    // cập nhật thông tin 1 hàng kết quả
    private void CapNhatHang(int thuHang, string ten, 
        int thoiGianCaNhan, int thoiGianHangNhat,
        bool khongHoanThanh, bool laNguoiChoiHienTai)
    {
        // chuyển thứ hạng thành chỉ số mảng
        int chiSo = thuHang - 1;

        // kiểm tra giới hạn mảng
        if (chiSo < 0 || chiSo >= danhSachHang.Length) return;

        // lấy hàng tương ứng với thứ hạng
        HangKetQuaOnline hang = danhSachHang[chiSo];

        // đăng ký sự kiện lựa chọn người chơi
        DangKyLuaChon(hang);

        // bỏ qua nếu hàng chưa được gán
        if (hang == null) return;

        // hiện thị thông tin người chơi
        hang.HienKetQua(thuHang, ten, thoiGianCaNhan,
            thoiGianHangNhat, khongHoanThanh);

        // lưu hàng của người chơi hiện tại
        if (laNguoiChoiHienTai)
        {
            hangCaNhan = hang;
        }
    }

    // nhận danh sách kết quả từ hệ thống cuộc đua
    public void NhanKetQua(List<DuLieuKetQuaOnline> danhSachKetQua,
        PlayerRef nguoiChoiHienTai)
    {
        // xóa lựa chọn của cuộc đua trước
        DatLaiLuaChon();

        // kiểm tra danh sách kết quả
        if (danhSachKetQua == null || danhSachKetQua.Count == 0) return;

        // ngăn hiện thị kết quả nhiều lần
        if (daHienKetQua) return;

        // ẩn toàn bộ hàng kết quả cũ
        AnTatCaHang();

        // lưu thời gian hoàn thành của người chiến thắng
        int thoiGianHangNhat = 0;

        // tìm người về đích hạng nhất
        foreach (DuLieuKetQuaOnline ketQua in danhSachKetQua)
        {
            if (ketQua.thuHang == 1 && !ketQua.khongHoanThanh)
            {
                thoiGianHangNhat = ketQua.thoiGianHoanThanh;
                break;
            }
        }

        // cập nhật từng hàng kết quả
        foreach (DuLieuKetQuaOnline ketQua in danhSachKetQua)
        {
            // xác định người chơi hiện tại
            bool laCaNhan = ketQua.nguoiChoi == nguoiChoiHienTai;

            // truyền dữ liệu vào hàng tương ứng
            CapNhatHang(
                ketQua.thuHang,
                ketQua.tenNguoiChoi,
                ketQua.thoiGianHoanThanh,
                thoiGianHangNhat,
                ketQua.khongHoanThanh,
                laCaNhan
             );

            // kiểm tra kết quả có thuộc người chơi trên máy này không
            if (ketQua.nguoiChoi == nguoiChoiHienTai)
            {
                // chuyển thứ hạng thành chỉ số trong mảng
                int chiSoHang = ketQua.thuHang - 1;

                // đảm bảo chỉ số nằm trong phạm vi danh sách
                if (chiSoHang >= 0 && chiSoHang < danhSachHang.Length)
                {
                    // mặc định lựa chọn hàng của người chơi hiện tại
                    ChonNguoiChoi(danhSachHang[chiSoHang]);
                }
            }
        }

        // phát Timeline sau khi cập nhật đầy đủ dữ liệu
        PhatTimelineKetQua();
    }

    // chuyển lựa chọn sang hàng kết quả khác
    private void ChonNguoiChoi(HangKetQuaOnline hang)
    {
        // bỏ qua nếu hàng không tồn tại hoặc đã được chọn
        if (hang == null || hang == hangDangChon)
            return;

        // tắt đường viền của hàng được chọn trước đó
        if (hangDangChon)
            hangDangChon.HienVienLuaChon(false);

        // ghi nhớ hàng vừa được lựa chọn
        hangDangChon = hang;

        // hiện thị đường viền củ hàng mới
        hangDangChon.HienVienLuaChon(true);
    }

    // đặt lại trạng thái lựa chọn người chơi
    private void DatLaiLuaChon()
    {
        // tắt đường viền của hàng đang được chọn
        if (hangDangChon != null)
            hangDangChon.HienVienLuaChon(false);

        // xóa thông tin hàng đã chọn
        hangDangChon = null;
    }

    // đăng ký sự kiện lựa chọn cho 1 hàng kết quả
    private void DangKyLuaChon(HangKetQuaOnline hang)
    {
        // bỏ qua nếu hàng kết quả không tồn tại
        if (hang == null)
            return;

        // hủy đăng ký cũ để tránh gọi sự kiện nhiều lần
        hang.KhiLuaChon -= ChonNguoiChoi;

        // đăng ký xử lý khi người chơi nhấn vào hàng
        hang.KhiLuaChon += ChonNguoiChoi;
    }

    // hủy đăng ký sự kiện khi giao diện bị hủy
    private void OnDestroy()
    {
        // kiểm tra danh sách hàng kết quả
        if (danhSachHang == null)
            return;

        // duyệt toàn bộ các hàng kết quả
        foreach (HangKetQuaOnline hang in danhSachHang)
        {
            // bỏ qua hàng chưa được thiết lập
            if (hang == null)
                continue;

            // hủy đăng ký sự kiện lựa chọn
            hang.KhiLuaChon -= ChonNguoiChoi;
        }
    }

    // bắt đầu hiệu ứng hiện thị bảng kết quả
    private void PhatTimelineKetQua()
    {
        // ngăn Timeline phát lại nhiều lần
        if (daHienKetQua) return;

        // kiểm tra các đối tượng cần thiết
        if (timelineKetQua == null || giaoDienKetQua == null) return;

        // đánh dấu bảng kết quả đã được kích hoạt
        daHienKetQua = true;

        // đặt lại trạng thái làm nổi bật
        daNoiBat = false;

        // khóa các nút chức năng
        DatTrangThaiNut(false);

        // hiện thị giao diện kết quả
        giaoDienKetQua.alpha = 1f;

        // cho phép giao diện kết quả nhận thao tác nhấn
        giaoDienKetQua.blocksRaycasts = true;

        // đưa Timeline về thời điểm bắt đầu
        timelineKetQua.time = 0;

        // áp dụng trạng thái tại Frame đầu tiên
        timelineKetQua.Evaluate();

        // phát Timeline bằng kết quả
        timelineKetQua.Play();
    }

    private void Awake()
    {
        // ẩn giao diện khi Scene vừa được tải
        if (giaoDienKetQua != null)
        {
            giaoDienKetQua.alpha = 0f;
            giaoDienKetQua.blocksRaycasts = false;
        }

        // ẩn toàn bộ hàng kết quả
        AnTatCaHang();

        // khóa các nút chức năng
        DatTrangThaiNut(false);

        // đặt lại trạng thái hiện thị
        daHienKetQua = false;
        daNoiBat = false;
    }

    private void Update()
    {
        // bỏ qua nếu chưa hiện thị bảng kết quả
        if (!daHienKetQua || timelineKetQua == null) return;

        // lấy thời gian hiện tại của Timeline
        double thoiGianHienTai = timelineKetQua.time;

        // làm nổi bật hàng cá nhân tại giây 4.5
        if (!daNoiBat && thoiGianHienTai >= thoiDiemNoiBat)
        {
            // kiểm tra hàng của người chơi hiện tại
            if (hangCaNhan != null)
            {
                hangCaNhan.CapNhatMauNen(true);
            }

            // đánh dấu đã thực hiện hiệu ứng
            daNoiBat = true;
        }

        // mở khóa các nút khi Timeline hoàn thành 
        if (!daMoKhoaNut &&
            thoiGianHienTai >= timelineKetQua.duration)
        {
            DatTrangThaiNut(true);
        }
    }
}
