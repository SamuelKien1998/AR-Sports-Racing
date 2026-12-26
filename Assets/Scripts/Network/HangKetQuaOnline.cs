using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HangKetQuaOnline : MonoBehaviour
{
    [Header("Thông tin người chơi")]
    [SerializeField] private TextMeshProUGUI hang;
    [SerializeField] private TextMeshProUGUI tenNguoiChoi;
    [SerializeField] private TextMeshProUGUI thoiGian;
    [SerializeField] private TextMeshProUGUI chenhLech;

    [Header("Giao diện hàng")]
    [SerializeField] private Image nenHang;
    [SerializeField] private Image duongNhan;

    [Header("Màu sắc thứ hạng")]
    [SerializeField] private Color mauHangNhat = new Color32(255, 215, 0, 255);
    [SerializeField] private Color mauHangNhi = new Color32(192, 192, 192, 255);
    [SerializeField] private Color mauHangBa = new Color32(205, 127, 50, 255);
    [SerializeField] private Color mauHangThuong = Color.white;

    [Header("Màu sắc trạng thái")]
    [SerializeField] private Color mauKhongHoanThanh = new Color32(255, 69, 69, 255);
    [SerializeField] private Color mauNenThuong = new Color32(32, 34, 44, 240);
    [SerializeField] private Color mauNenCaNhan = new Color32(85, 70, 15, 245);

    [Header("Lựa chọn người chơi")]
    [SerializeField] private Button nutLuaChon;
    [SerializeField] private GameObject vienLuaChon;

    // thông báo khi người chơi lựa chọn 1 hàng kết quả
    public event System.Action<HangKetQuaOnline> KhiLuaChon;

    // đăng ký sự kiện nhấn nút
    private void OnEnable()
    {
        if (nutLuaChon != null)
            nutLuaChon.onClick.AddListener(NhanLuaChon);
    }

    // hủy đăng ký sự kiện nhấn nút
    private void OnDisable()
    {
        if (nutLuaChon != null)
            nutLuaChon.onClick.RemoveListener(NhanLuaChon);
    }

    // cập nhật thứ hạng và màu sắc tương ứng
    private void CapNhatThuHang(int thuHang)
    {
        // xác định hậu tố thứ hạng
        string hauTo = thuHang switch
        {
            1 => "ST",
            2 => "ND",
            3 => "RD",
            _ => "TH"
        };

        // xác định màu sắc theo thứ hạng
        Color mauHang = thuHang switch
        {
            1 => mauHangNhat,
            2 => mauHangNhi,
            3 => mauHangBa,
            _ => mauHangThuong
        };

        // hiện thị thứ hạng
        hang.text = thuHang.ToString() + hauTo;

        // cập nhật màu chữ và đường nhấn
        hang.color = mauHang;
        duongNhan.color = mauHang;
    }

    // chuyển thời gian từ mili giây sang định dạng phút giây
    private string DinhDangThoiGian(int tongMiliGiay)
    {
        // tính số phút
        int phut = tongMiliGiay / 60000;

        // tính số giây còn lại
        int giay = (tongMiliGiay / 1000) % 60;

        // tính số mili giây còn lại
        int miliGiay = tongMiliGiay % 1000;

        // trả về chuỗi thời gian đã định dạng
        return $"{phut:00}:{giay:00}.{miliGiay:000}";
    }

    // tính thời gian chênh lệch với người chiến thắng
    private string DinhDangChenhLech(int thoiGianCaNhan, int thoiGianHangNhat)
    {
        // kiểm tra dữ liệu thời gian chưa hợp lệ
        if (thoiGianCaNhan <= 0 || thoiGianHangNhat <= 0)
            return "_";

        // tính số mili giây chênh lệch
        int khoangCach = thoiGianCaNhan - thoiGianHangNhat;

        // bỏ qua nếu không có chênh lệch hoặc dữ liệu không hợp lệ
        if (khoangCach <= 0) return "_";

        // tính số giây chênh lệch
        int giay = khoangCach / 1000;

        // tính số mili giây còn lại
        int miliGiay = khoangCach % 1000;

        // trả về chuỗi thời gian chênh lệch
        return $"+{giay}.{miliGiay:000}s";
    }

    // cập nhật thành tích của người chơi
    private void CapNhatThanhTich(int thoiGianCaNhan,
        int thoiGianHangNhat, bool khongHoanThanh)
    {
        // xử lý người chơi không hoàn thành cuộc đua
        if (khongHoanThanh)
        {
            thoiGian.text = "DNF";
            thoiGian.color = mauKhongHoanThanh;
            chenhLech.text = "_";
            return;
        }

        // khôi phục màu chữ thời gian mặc định
        thoiGian.color = Color.white;

        // hiện thị thời gian hoàn thành cuộc đua
        thoiGian.text = DinhDangThoiGian(thoiGianCaNhan);

        // hiện thị thời gian chênh lệch với người chiến thắng
        chenhLech.text = DinhDangChenhLech(
            thoiGianCaNhan, thoiGianHangNhat);
    }

    // làm nổi bật hàng kết quả của người chơi hiện tại
    public void CapNhatMauNen(bool laNguoiChoiHienTai)
    {
        // lựa chọn màu nền tương ứng
        nenHang.color = laNguoiChoiHienTai
            ? mauNenCaNhan
            : mauNenThuong;
    }

    // hiện thị hoặc ẩn đường viền lựa chọn
    public void HienVienLuaChon(bool hien)
    {
        if (vienLuaChon == null)
            return;

        vienLuaChon.SetActive(hien);
    }

    // thông báo hàng kết quả được lựa chọn
    private void NhanLuaChon()
    {
        KhiLuaChon?.Invoke(this);
    }

    // hiện thị toàn bộ thông tin của 1 người chơi
    public void HienKetQua(int thuHang, string ten, int thoiGianCaNhan,
        int thoiGianHangNhat, bool khongHoanThanh)
    {
        // hiện thị hàng kết quả
        gameObject.SetActive(true);

        // cập nhật thứ hạng màu sắc
        CapNhatThuHang(thuHang);

        // hiện thị tên người chơi
        tenNguoiChoi.text = ten;

        // cập nhật thành tích và thời gian chênh lệch
        CapNhatThanhTich(thoiGianCaNhan, thoiGianHangNhat, khongHoanThanh);

        // khôi phục màu nền mặc định trước khi chạy hiệu ứng
        CapNhatMauNen(false);
    }

    // ẩn hàng kết quả không có người chơi
    public void AnKetQua()
    {
        // vô hiệu hóa hàng kết quả
        gameObject.SetActive(false);
    }
}
