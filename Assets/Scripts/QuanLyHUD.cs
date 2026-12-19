using UnityEngine;
using TMPro; // sử dụng các chức năng của TextMeshPro
using UnityEngine.UI;

public class QuanLyHUD : MonoBehaviour
{
    public DieuKhienXe dieuKhien; // tham chiếu hệ thống điều khiển xe
    public TextMeshProUGUI chuTocDo; // tham chiếu văn bản hiện thị tốc độ
    public QuanLyVongDua quanLyVong; // tham chiếu hệ thống quản lý vòng đua
    public TextMeshProUGUI chuVongDua; // tham chiếu văn bản hiện thị vòng đua
    public Rigidbody xe; // tham chiếu Rigibody của xe người chơi
    public TextMeshProUGUI chuThoiGian; // tham chiếu văn bản hiện thị thời gian đua
    public QuanLyThoiGian quanLyThoiGian; // tham chiếu hệ thống quản lý thời gian
    public TextMeshProUGUI chuThuHang; // tham chiếu văn bản hiện thị thứ hạng
    public Image[] oHang; // tham chiếu các ô thứ hạng
    public TextMeshProUGUI[] chuHang; // tham chiếu văn bản các ô thứ hạng
    public Color32 mauNenThuong = new Color32(48, 59, 75, 255); // màu nền ô thứ hạng bình thường
    public Color32 mauNenChon = new Color32(250, 204, 21, 255); // màu nền ô thứ hạng hiện tại
    public Color32 mauChuThuong = new Color32(148, 163, 184, 255); // màu chữ ô thứ hạng bình thường
    public Color32 mauChuChon = new Color32(20, 26, 35, 255); // màu chữ ô thứ hạng hiện tại

    // giới hạn thanh trượt kiểm thử từ hạng 1 đến hạng 6
    [Range(1, 6)]
    public int hangThu = 1; // lưu thứ hạng giả lập

    public GameObject hudSlipstream; // tham chiếu giao diện núp gió
    public bool dangNupGio = false; // lưu trạng thái núp gió giả lập
    public GameObject hudCanhBao; // tham chiếu giao diện cảnh báo vi phạm
    public TextMeshProUGUI chuCanhBao; // tham chiếu văn bản cảnh báo vi phạm
    
    // các loại vi phạm trong cuộc đua
    public enum LoaiViPham
    {
        Khong,
        NguocChieu,
        NgoaiDuong
    }

    public LoaiViPham viPham = LoaiViPham.Khong; // lưu trạng thái vi phạm hiện tại

    // Update is called once per frame
    void Update()
    {
        // cập nhật HUD tốc độ
        CapNhatTocDo();

        // cập nhật HUD vòng đua
        CapNhatVongDua();

        // cập nhật HUD thời gian
        CapNhatThoiGian();

        // cập nhật HUD thứ hạng
        CapNhatThuHang();

        // cập nhật HUD núp gió mỗi khung hình
        CapNhatNupGio();

        // cập nhật HUD canh báo vi phạm mỗi khung hình
        CapNhatCanhBao();
    }

    // cập nhật HUD tốc độ
    private void CapNhatTocDo()
    {
        // kiểm tra tham chiếu hợp lệ
        if (dieuKhien == null || chuTocDo == null) return;

        // lấy tốc độ hiện tại của xe
        var tocDo = dieuKhien.LayTocDo();

        // làm tròn tốc độ để hiện thị
        var soTocDo = Mathf.RoundToInt(tocDo);

        // cập nhật tốc độ lên giao diện
        chuTocDo.text = soTocDo.ToString();
    }

    // cập nhật HUD vòng đua
    private void CapNhatVongDua()
    {
        // kiểm tra tham chiếu vòng đua hợp lệ
        if (quanLyVong == null || chuVongDua == null || xe == null) return;

        // lấy số vòng đã hoàn thành của xe người chơi
        var soVong = quanLyVong.LaySoVong(xe);

        // tính vòng đua hiện tại
        var vongHienTai = Mathf.Clamp(soVong + 1, 1, 3);

        chuVongDua.text = $"{vongHienTai}/3";
    }

    // cập nhật HUD thời gian
    private void CapNhatThoiGian()
    {
        // kiểm tra tham chiếu thời gian hợp lệ
        if (quanLyThoiGian == null || chuThoiGian == null) return;

        // lấy tổng thời gian đua
        var thoiGian = quanLyThoiGian.LayTongThoiGian();

        // chuyển tổng thời gian thành mili giây
        var tongMiliGiay = Mathf.FloorToInt(thoiGian * 1000);

        // tính số phút
        var phut = tongMiliGiay / 60000;

        // tính số giây
        var giay = (tongMiliGiay / 1000) % 60;

        // tính phần mili giây
        var miliGiay = tongMiliGiay % 1000;

        // cập nhật thời gian đua lên giao diện
        chuThoiGian.text = $"{phut:D2}:{giay:D2}.{miliGiay:D3}";
    }

    // cập nhật HUD thứ hạng
    private void CapNhatThuHang()
    {
        // kiểm tra tham chiếu văn bản thứ hạng
        if (chuThuHang == null) return;

        // xác định hậu tố  tương ứng với thứ hạng
        var hauTo = hangThu switch
        {
            1 => "ST",
            2 => "ND",
            3 => "RD",
            _ => "TH"
        };

        // cập nhật thứ hạng lên giao diện
        chuThuHang.text = $"{hangThu}{hauTo}";

        // kiểm tra tham chiếu 2 mảng thứ hạng
        if (oHang == null || chuHang == null) return;

        // kiểm tra số lượng phần tử
        if (oHang.Length != 6 || chuHang.Length != 6) return;

        // duyệt qua từng ô thứ hạng
        for (int i = 0; i < oHang.Length; i++)
        {
            // bỏ qua ô thứ hạng chưa được gán đầy đủ
            if (oHang[i] == null || chuHang[i] == null) continue;

            // xác định ô thứ hạng hiện tại
            var dangChon = i + 1 == hangThu;

            // cập nhật màu nền ô thứ hạng
            oHang[i].color = dangChon ? mauNenChon : mauNenThuong;

            // cập nhật màu chữ ô thứ hạng
            chuHang[i].color = dangChon ? mauChuChon : mauChuThuong;
        }
    }

    // cập nhật trạng thái hiện thị HUD núp gió
    public void CapNhatNupGio()
    {
        // kiểm tra tham chiếu giao diện núp gió
        if (hudSlipstream == null) return;

        // cập nhật trạng thái hiện thị giao diện núp gió
        hudSlipstream.SetActive(dangNupGio);
    }

    // cập nhật giao diện cảnh báo vi phạm
    public void CapNhatCanhBao()
    {
        // kiểm tra tham chiếu giao diện cảnh báo hợp lệ
        if (hudCanhBao == null || chuCanhBao == null) return;

        // cập nhật trạng thái hiện thị cảnh báo
        hudCanhBao.SetActive(viPham != LoaiViPham.Khong);

        // cập nhật nội dung cảnh báo theo loại vi phạm
        chuCanhBao.text = viPham switch
        {
            LoaiViPham.NguocChieu => "SAI HƯỚNG",
            LoaiViPham.NgoaiDuong => "RA NGOÀI ĐƯỜNG ĐUA",
            _ => ""
        };
    }
}
