using UnityEngine;
using TMPro; // sử dụng các chức năng của TextMeshPro
using UnityEngine.UI;

public class QuanLyHUD : MonoBehaviour
{
    // tham chiếu hệ thống điều khiển xe
    public DieuKhienXe dieuKhien; 

    // tham chiếu văn bản hiện thị tốc độ
    public TextMeshProUGUI chuTocDo; 

    // tham chiếu hệ thống quản lý vòng đua
    public QuanLyVongDua quanLyVong; 

    // tham chiếu văn bản hiện thị vòng đua
    public TextMeshProUGUI chuVongDua; 

    // tham chiếu Rigibody của xe người chơi
    public Rigidbody xe;

    // tham chiếu văn bản hiện thị thời gian đua
    public TextMeshProUGUI chuThoiGian; 

    // tham chiếu hệ thống quản lý thời gian
    public QuanLyThoiGian quanLyThoiGian;

    // tham chiếu văn bản hiện thị thứ hạng
    public TextMeshProUGUI chuThuHang; 

    // tham chiếu các ô thứ hạng
    public Image[] oHang;

    // tham chiếu văn bản các ô thứ hạng
    public TextMeshProUGUI[] chuHang;

    // màu nền ô thứ hạng bình thường
    public Color32 mauNenThuong = new Color32(48, 59, 75, 255);

    // màu nền ô thứ hạng hiện tại
    public Color32 mauNenChon = new Color32(250, 204, 21, 255); 

    // màu chữ ô thứ hạng bình thường
    public Color32 mauChuThuong = new Color32(148, 163, 184, 255); 

    // màu chữ ô thứ hạng hiện tại
    public Color32 mauChuChon = new Color32(20, 26, 35, 255); 

    // giới hạn thanh trượt kiểm thử từ hạng 1 đến hạng 6
    [Range(1, 6)]
    public int hangThu = 1; // lưu thứ hạng giả lập

    // tham chiếu giao diện núp gió
    public GameObject hudSlipstream;

    // lưu trạng thái núp gió giả lập
    public bool dangNupGio = false;

    // tham chiếu giao diện cảnh báo vi phạm
    public GameObject hudCanhBao; 

    // tham chiếu văn bản cảnh báo vi phạm
    public TextMeshProUGUI chuCanhBao;

    // tham chiếu đến hệ thống quản lý cuộc đua Online
    [SerializeField] private QuanLyCuocDuaOnline cuocDuaOnline;

    


    // tham chiếu đến xe Online của người chơi hiện tại
    private QuanLyXeOnline xeOnline;

    // lưu số ô thứ hạng đã hiện trước đó
    private int soOHangTruoc = -1;

    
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

        // cập nhật số ô thứ hạng theo số người chơi
        CapNhatSoOHang();

        // cập nhật HUD thứ hạng
        CapNhatThuHang();

        // cập nhật HUD núp gió mỗi khung hình
        CapNhatNupGio();

        // cập nhật HUD canh báo vi phạm mỗi khung hình
        CapNhatCanhBao();
    }

    // tiếp nhận xe Online của người chơi hiện tại
    public void DatXeOnline(QuanLyXeOnline xe)
    {
        // lưu tham chiếu đến xe Online để cập nhật HUD
        xeOnline = xe;
    }

    // cập nhật HUD tốc độ
    private void CapNhatTocDo()
    {
        // dừng cập nhật nếu không có Text hiện thị tốc độ
        if (chuTocDo == null) return;

        // khởi tạo tốc độ mặc định
        float tocDo = 0f;

        // lấy tốc độ đã đồng bộ của xe Online
        if (xeOnline != null && xeOnline.Object != null && xeOnline.Object.IsValid)
        {
            tocDo = xeOnline.tocDoOnline;
        }
        // lấy tốc độ của xe Offline
        else if (dieuKhien != null)
        {
            tocDo = dieuKhien.LayTocDo();
        }

        // làm tròn tốc độ để hiện thị
        var soTocDo = Mathf.RoundToInt(tocDo);

        // cập nhật tốc độ lên giao diện
        chuTocDo.text = soTocDo.ToString();
    }

    // gán xe Online cho HUD của người chơi
    public void GanXeOnline(QuanLyXeOnline xeNguoiChoi)
    {
        // kiểm tra xe hợp lệ
        if (xeNguoiChoi == null) return;

        // chỉ nhận xe thuộc quyền điều khiển của người chơi
        if (!xeNguoiChoi.HasInputAuthority) return;

        // lưu tham chiếu xe Online
        xeOnline = xeNguoiChoi;
    }

    // cập nhật HUD vòng đua
    private void CapNhatVongDua()
    {
        // kiểm tra giao diện vòng đua
        if (chuVongDua == null) return;

        // khởi tạo số vòng đã hoàn thành
        int soVong = 0;

        // lấy số vòng của xe Online
        if (xeOnline != null &&
            xeOnline.Object != null &&
            xeOnline.Object.IsValid &&
            xeOnline.HasInputAuthority)
        {
            soVong = xeOnline.SoVongDaHoanThanh;
        }
        // lấy số vòng của xe Offline
        else if (quanLyVong != null && xe != null)
        {
            soVong = quanLyVong.LaySoVong(xe);
        }

        // tính vòng đua hiện tại
        var vongHienTai = Mathf.Clamp(soVong + 1, 1, 3);

        chuVongDua.text = $"{vongHienTai}/3";
    }

    // cập nhật HUD thời gian
    private void CapNhatThoiGian()
    {
        // kiểm tra giao diện thời gian
        if (chuThoiGian == null) return;

        // kiểm tra người chơi không hoàn thành cuộc đua
        if (xeOnline != null &&
            xeOnline.Object != null &&
            xeOnline.Object.IsValid &&
            xeOnline.HasInputAuthority &&
            xeOnline.KhongHoanThanh)
        {
            // hiện thị trạng thái DNF trên HUD thời gian
            chuThoiGian.text = "DNF";

            // dừng cập nhật thời gian thông thường
            return;
        }

        // khởi tạo thời gian cuộc đua
        float thoiGian = 0f;

        // lấy thời gian khi hệ thống cuộc đua Online đã hoạt động
        if (cuocDuaOnline != null &&
            cuocDuaOnline.Object != null &&
            cuocDuaOnline.Object.IsValid)
        {
            // kiểm tra xe của người chơi đã về đích hay chưa
            if (xeOnline != null &&
                xeOnline.Object != null &&
                xeOnline.Object.IsValid &&
                xeOnline.HasInputAuthority &&
                xeOnline.DaVeDich)
            {
                // hiện thị thành tích cố định khi đã về đích
                thoiGian = cuocDuaOnline.LayThoiGianHoanThanh(xeOnline);
            }
            else
            {
                // tiếp tục cập nhật thời gian cuộc đua
                thoiGian = cuocDuaOnline.LayThoiGianDua();
            }
        }
        // lấy thời gian từ hệ thống Offline
        else if (quanLyThoiGian != null)
        {
            thoiGian = quanLyThoiGian.LayTongThoiGian();
        }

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

    // cập nhật số ô thứ hạng theo số người chơi
    private void CapNhatSoOHang()
    {
        // kiểm tra danh sách giao diện
        if (oHang == null || chuHang == null) return;

        // mặc định hiện thị toàn bộ ô ở chế độ Offline
        int soNguoiChoi = oHang.Length;

        // kiểm tra hệ thống cuộc đua Online
        if (cuocDuaOnline != null &&
            cuocDuaOnline.Object != null &&
            cuocDuaOnline.Object.IsValid)
        {
            // đặt lại số người chơi trước jgi đếm
            soNguoiChoi = 0;

            // đếm người chơi đang kết nối trong phòng
            foreach (var nguoiChoi in cuocDuaOnline.Runner.ActivePlayers)
            {
                soNguoiChoi++;
            }

            // giới hạn số ô theo giao diện hiện có
            soNguoiChoi = Mathf.Clamp(soNguoiChoi, 0, oHang.Length);

            // không cập nhật lại giao diện nếu số lượng không đổi
            if (soNguoiChoi == soOHangTruoc) return;

            // lưu số lượng ô đang hiện thị
            soOHangTruoc = soNguoiChoi;

            // duyệt toàn bộ các ô thứ hạng
            for (int  i = 0; i < oHang.Length; i++)
            {
                // xác định ô cần hiện thị
                bool hienThi = i < soNguoiChoi;

                // hiện hoặc ẩn nền ô thứ hạng
                if (oHang[i] != null)
                {
                    oHang[i].gameObject.SetActive(hienThi);
                }

                // hiện hoặc ẩn chữ số thứ hạng
                if (i < chuHang.Length && chuHang[i] != null)
                {
                    chuHang[i].gameObject.SetActive(hienThi);
                }
            }
        }
    }

    // cập nhật HUD thứ hạng
    private void CapNhatThuHang()
    {
        // mặc định sử dụng thứ hạng Offline hiện tại
        int hangHienThi = hangThu;

        // kiểm tra xe Online của người chơi
        if (xeOnline != null &&
            xeOnline.Object != null &&
            xeOnline.Object.IsValid &&
            xeOnline.HasInputAuthority)
        {
            // lấy thứ hạng thực tế do Host đồng bộ
            if (xeOnline.ThuHang > 0)
            {
                hangHienThi = xeOnline.ThuHang;
            }
        }

        // kiểm tra tham chiếu văn bản thứ hạng
        if (chuThuHang == null) return;

        // xác định hậu tố  tương ứng với thứ hạng
        var hauTo = hangHienThi switch
        {
            1 => "ST",
            2 => "ND",
            3 => "RD",
            _ => "TH"
        };

        // cập nhật thứ hạng lên giao diện
        chuThuHang.text = $"{hangHienThi}{hauTo}";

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
            var dangChon = i + 1 == hangHienThi;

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
