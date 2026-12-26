using UnityEngine;
using Fusion;
using TMPro; // sử dụng hệ thống TextMeshProUGUI
using UnityEngine.Playables;
using System.Collections.Generic;

public class QuanLyCuocDuaOnline : NetworkBehaviour
{
    // danh sách các trạng thái của cuộc đua Online
    public enum TrangThaiDua
    {
        ChoSanSang,
        DemNguoc,
        DangDua,
        KetThuc
    }

    // đồng bộ trạng thái cuộc đua giữa các may
    [Networked] public TrangThaiDua TrangThai { get; set; }

    // đồng bộ mốc thòi gian kết thúc đếm ngược
    [Networked] public TickTimer BoDem { get; set; }

    // đồng bộ Tick bắt đầu cuộc đua giữa Host và Client
    [Networked] public int TickXuatPhat { get; set; }

    // đồng bộ người chơi chiến thắng cuộc đua
    [Networked] public PlayerRef NguoiChienThang { get; set; }

    // đồng bộ thời điểm người chiến thắng về đích
    [Networked] public int TickVeDich { get; set; }

    // đồng bộ bộ đếm kết thúc cuộc đua
    [Networked] public TickTimer BoDemKetThuc { get; set; }

    // thời gian chờ sau khi người đầu tiên về đích
    [SerializeField] private float thoiGianChoKetThuc = 30f;



    [Header("Hệ thống thứ hạng")]

    // danh sách Waypoint theo thứ hạng đường đua
    [SerializeField] private Transform[] danhSachWaypoint;

    // lưu chiều dài từng đoạn đường
    private float[] chieuDaiDoan;

    // lưu tổng chiều dài từ đầu vòng đến từng Waypoint
    private float[] quangDuongTichLuy;

    // lưu tổng chều dài 1 vòng đua
    private float tongChieuDaiVong;

    // tham chiếu vị trí vạch đích thực tế
    [SerializeField] private Transform vachDich;

    // lưu tiến độ của vạch đích trên đường đua
    private float tienDoVachDich;

    // khoảng thời gian giữa 2 lần cập nhật thứ hạng
    [SerializeField] private float chuKyThuHang = 0.1f;

    // bộ đếm thời gian cập nhật thứ hạng trên Host
    private TickTimer boDemThuHang;


    // thời gian đếm ngược trước khi xuất phát
    [SerializeField] private float thoiGianDemNguoc = 5f;

    // thời gian hiện thị chữ GO khi cuộc đua bắt đầu
    [SerializeField] private float thoiGianHienGO = 1f;


    // tham chiếu đến hệ thống quản lý Multiplayer
    private QuanLyNetwork quanLyNetwork;

    [Header("Giao diện đếm ngược")]

    // tái sử dụng Text đếm ngược Offline
    [SerializeField] private TextMeshProUGUI chuDemNguoc;

    // nhóm giao diện đếm ngược và xuất phát
    [SerializeField] private GameObject nhomDemNguoc;

    // Timeline hiệu ứng đếm ngược
    [SerializeField] private PlayableDirector hieuUngDemNguoc;

    // Timeline hiệu ứng xuất phát
    [SerializeField] private PlayableDirector hieuUngXuatPhat;

    // lưu hiệu ứng đang được sử dụng
    private PlayableDirector hieuUngHienTai;

    // lưu trạng thái cuộc đua trước đó để xử lý giao diện
    private TrangThaiDua trangThaiTruoc;


    // khởi tạo hệ thống quản lý cuộc đua khi đối tượng mạng được tạo
    public override void Spawned()
    {
        

        // tìm hệ thống quản lý Multiplayer trong Scene
        quanLyNetwork = FindFirstObjectByType<QuanLyNetwork>();

        // khởi tạo trạng thái giao diện ban đầu
        trangThaiTruoc = TrangThaiDua.ChoSanSang;

        // chỉ Host khởi tạo trạng thái cuộc đua
        if (!HasStateAuthority) return;

        // thông báo lỗi nếu không tìm thấy hệ thống quản lý mạng
        if (quanLyNetwork == null)
        {
            Debug.LogError("Không tìm thấy QuanLyNetwork!", this);
            return;
        }

        // đặt trạng thái ban đầu là chờ người chơi sẵn sàng
        TrangThai = TrangThaiDua.ChoSanSang;

        // đặt bộ đếm về trạng thái chưa hoạt động
        BoDem = TickTimer.None;

        // đặt lại mốc thời gian xuất phát
        TickXuatPhat = 0;

        // khởi tạo trạng thái chưa có người chiến thắng
        NguoiChienThang = PlayerRef.None;

        // đặt lại thời điểm về đích
        TickVeDich = 0;

        // đặt lại bộ đếm kết thúc cuộc đua
        BoDemKetThuc = TickTimer.None;

        // khởi tạo dữ liệu đường đua phục vụ tính thứ hạng
        TinhChieuDaiDuongDua();

        // xác định mốc xuất phát thực tế của vòng đua
        TinhTienDoVachDich();

        
    }

    // cập nhật các giai đoạn xuất phát theo nhịp mạng
    public override void FixedUpdateNetwork()
    {
        // chỉ cho phép Host quản lý trạng thái cuộc đua
        if (!HasStateAuthority) return;

        // xử lý theo trạng thái hiện tại của cuộc đua
        switch (TrangThai)
        {
            case TrangThaiDua.ChoSanSang:

                // kiểm tra điều kiện và bắt đầu đếm ngược
                BatDauDemNguoc();
                break;

            case TrangThaiDua.DemNguoc:

                // hủy đếm ngược nếu không còn đủ điều kiện xuất phát
                if (quanLyNetwork == null || !quanLyNetwork.DuDieuKienXuatPhat())
                {
                    HuyDemNguoc();
                    break;
                }

                // bắt đầu cuộc đua khi bộ đếm kết thúc
                if (BoDem.Expired(Runner))
                {
                    BatDauCuocDua();
                }

                break;

            case TrangThaiDua.DangDua:

                // kiểm tra điều kiện kết thúc cuộc đua
                if (DuDieuKienKetThuc())
                {
                    // kết thúc và chốt kết quả toàn bộ người chơi
                    KetThucCuocDua();
                    break;
                }

                // kiểm tra đã đến thời điểm cập nhật thứ hạng
                if (boDemThuHang.ExpiredOrNotRunning(Runner))
                {
                    // tính thứ hạng toàn bộ người chơi
                    CapNhatThuHang();

                    // khởi tạo bộ đếm cho lần cập nhật tiếp theo
                    boDemThuHang = TickTimer.CreateFromSeconds(
                        Runner,
                        chuKyThuHang
                     );
                }

                break;

               
        }
    }

    // cập nhật giao diện cuộc đua trên cả Host và Client
    public override void Render()
    {
        // cập nhật giao diện Multiplayer
        CapNhatGiaoDienMultiplayer();

        // cập nhật giao diện đếm ngược và chữ GO
        CapNhatDemNguoc();
    }

    // bắt đầu đếm ngược xuất phát cho toàn bộ người chơi
    public void BatDauDemNguoc()
    {
        // chỉ cho phép Host bắt đầu đếm ngược
        if (!HasStateAuthority) return;

        // chỉ bắt đầu khi cuộc đua đang chờ sẵn sàng
        if (TrangThai != TrangThaiDua.ChoSanSang) return;

        // kiểm tra điều kiện xuất phát của phòng
        if (quanLyNetwork == null || !quanLyNetwork.DuDieuKienXuatPhat()) return;

        // tạo bộ đếm thời gian đồng bộ qua mạng
        BoDem = TickTimer.CreateFromSeconds(Runner, thoiGianDemNguoc);

        // chuyển cuộc đua sang trạng thái đếm ngược
        TrangThai = TrangThaiDua.DemNguoc;
    }

    // hủy đếm ngược khi phòng không còn đủ điều kiện xuất phát
    public void HuyDemNguoc()
    {
        // chỉ cho phép Host hủy đếm ngược
        if (!HasStateAuthority) return;

        // chỉ thực hiện khi cuộc đua đang đếm ngược
        if (TrangThai != TrangThaiDua.DemNguoc) return;

        // xóa bộ đếm thời gian hiện tại
        BoDem = TickTimer.None;

        // đưa cuộc đua về trạng thái chờ sẵn sàng
        TrangThai = TrangThaiDua.ChoSanSang;
    }

    // bắt đầu cuộc đua và mở khóa điều khiển cho toàn bộ xe
    public void BatDauCuocDua()
    {
        // chỉ cho phép Host bắt đầu cuộc đua
        if (!HasStateAuthority) return;

        // kiểm tra cuộc đua đang trong giai đoạn đếm ngược
        if (TrangThai != TrangThaiDua.DemNguoc) return;

        // dừng xử lý nếu bộ đếm chưa kết thúc
        if (!BoDem.Expired(Runner)) return;

        // hủy đếm ngược nếu phòng không còn đủ điều kiện xuát phát
        if (quanLyNetwork == null || !quanLyNetwork.DuDieuKienXuatPhat())
        {
            HuyDemNguoc();
            return;
        }

        // lấy danh sách toàn bộ xe Online trong phòng
        var danhSachXe = Runner.GetAllBehaviours<QuanLyXeOnline>();

        // duyệt từng xe Online
        foreach (var xe in danhSachXe)
        {
            // bỏ qua xe không hợp lệ
            if (xe == null || xe.Object == null || !xe.Object.IsValid) continue;

            // chỉ xử lý xe thuộc quyền quản lý trạng thái của Host
            if (!xe.HasStateAuthority) continue;

            // mở khóa điều khiển xe
            xe.choPhepLai = true;
        }

        // tạo bộ đếm thời gian hiện thị chữ GO
        BoDem = TickTimer.CreateFromSeconds(Runner, thoiGianHienGO);

        // ghi nhận tick mạng khi cuộc đua bắt đầu
        TickXuatPhat = Runner.Tick.Raw;

        // cho phép cập nhật thứ hạng ngay khi bắt đầu đua
        boDemThuHang = TickTimer.None;

        // chuyển sang trạng thái đang đua
        TrangThai = TrangThaiDua.DangDua;
    }

    // tính thời gian cuộc đua theo thời gian mạng
    public float LayThoiGianDua()
    {
        // chưa bắt đầu cuộc đua
        if (TrangThai != TrangThaiDua.DangDua) return 0f;

        // tính số Tick đã trôi qua
        int soTick = Runner.Tick.Raw - TickXuatPhat;

        // chuyển số Tick thành giay và tránh giá trị âm
        return Mathf.Max(0f, soTick * Runner.DeltaTime);
    }

    // xác nhận người chiến thắng cuộc đua
    public void XacNhanChienThang(QuanLyXeOnline xe)
    {
        // chỉ Host được xác nhận kết quả
        if (!HasStateAuthority) return;

        // chỉ xử lý khi cuộc đua đang diễn ra
        if (TrangThai != TrangThaiDua.DangDua) return;

        // không thay đổi kết quả đã xác nhận
        if (NguoiChienThang != PlayerRef.None) return;

        // kiểm tra xe hợp lệ
        if (xe == null || xe.Object == null || !xe.Object.IsValid) return;

        // kiểm tra xe đã hoàn thành đủ 3 vòng
        if (!xe.DaVeDich || xe.SoVongDaHoanThanh < 3) return;

        // kiểm tra xe có người chơi điều khiển
        if (xe.Object.InputAuthority == PlayerRef.None) return;

        // lưu người chơi chiến thắng
        NguoiChienThang = xe.Object.InputAuthority;

        // ghi nhận thời điểm về đích
        TickVeDich = Runner.Tick.Raw;

        // bắt đầu đếm ngược 30 giây khi có người chiến thắng
        BoDemKetThuc = TickTimer.CreateFromSeconds(
            Runner,
            thoiGianChoKetThuc
         );
    }

    // kiểm tra tất cả người chơi đã hoàn thành cuộc đua
    private bool TatCaDaVeDich()
    {
        // chỉ Host được kiểm tra
        if (!HasStateAuthority) return false;

        // chưa có người chiến thắng
        if (NguoiChienThang == PlayerRef.None) return false;

        // lấy danh sách toàn bộ xe Online
        var danhSachXe = Runner.GetAllBehaviours<QuanLyXeOnline>();

        // đếm số người chơi đang kết nối
        int soNguoiChoi = 0;

        // duyệt từng người chơi trong phòng
        foreach (var nguoiChoi in Runner.ActivePlayers)
        {
            soNguoiChoi++;

            // mặc định người chơi chưa hoàn thành
            bool daHoanThanh = false;

            // tìm xe thuộc quyền điều khiển của người chơi
            foreach (var xe in danhSachXe)
            {
                // bỏ qua xe không hợp lệ
                if (xe == null || xe.Object == null ||
                    !xe.Object.IsValid) continue;

                // bỏ qua xe của người khác
                if (xe.Object.InputAuthority != nguoiChoi) continue;

                // lấy trạng thái hoàn thành của xe
                daHoanThanh = xe.DaVeDich;
                break;
            }

            // chỉ cần 1 người chưa về đích thì tiếp tục đua
            if (!daHoanThanh) return false;
        }

        // tất cả người chơi còn kết nối đã về đích
        return soNguoiChoi > 0;
    }

    // kiểm tra điều kiện kết thúc cuộc đua
    private bool DuDieuKienKetThuc()
    {
        // chỉ Host được kiểm tra
        if (!HasStateAuthority) return false;

        // chỉ kiểm tra khi cuộc đua đang diễn ra
        if (TrangThai != TrangThaiDua.DangDua) return false;

        // chưa có người chiến thắng
        if (NguoiChienThang == PlayerRef.None) return false;

        // kết thúc khi hết thời gian chờ
        if (BoDemKetThuc.Expired(Runner)) return true;

        // kết thúc sớm nếu tất cả người chơi đã về dích
        if (TatCaDaVeDich()) return true;

        // tiếp tục cuộc đua
        return false;
    }

    // tạo dữ liệu kết quả của 1 người chơi
    private DuLieuKetQuaOnline TaoDuLieuKetQua(QuanLyXeOnline xe)
    {
        // lấy mã định danh người chơi điều khiển xe
        PlayerRef nguoiChoi = xe.Object.InputAuthority;

        // tạo dữ liệu kết quả
        DuLieuKetQuaOnline ketQua = new DuLieuKetQuaOnline
        {
            nguoiChoi = nguoiChoi,
            tenNguoiChoi = $"Player {nguoiChoi.PlayerId}",
            thuHang = xe.ThuHang,
            thoiGianHoanThanh = Mathf.RoundToInt(LayThoiGianHoanThanh(xe) * 1000f),
            khongHoanThanh = xe.KhongHoanThanh
        };

        // trả về dữ liệu đã thu thập
        return ketQua;
    }

    //thu thập kết quả của toàn bộ người chơi trong phòng
    public List<DuLieuKetQuaOnline> LayDanhSachKetQua()
    {
        // tạo danh sách lưu kết quả
        List<DuLieuKetQuaOnline> danhSachKetQua = new List<DuLieuKetQuaOnline>();

        // chỉ lấy kết quả khi cuộc đua đã kết thúc
        if (TrangThai != TrangThaiDua.KetThuc)
        {
            return danhSachKetQua;
        }

        // lấy toàn bộ xe Online
        var danhSachXe = Runner.GetAllBehaviours<QuanLyXeOnline>();

        // duyệt qua từng xe
        foreach (var xe in danhSachXe)
        {
            // bỏ qua xe không hợp lệ
            if (xe == null || xe.Object == null || !xe.Object.IsValid)
                continue;

            // bỏ qua xe không có người điều khiển
            if (xe.Object.InputAuthority == PlayerRef.None)
                continue;

            // tạo dữ liệu kết quả của từng xe
            DuLieuKetQuaOnline ketQua = TaoDuLieuKetQua(xe);

            // thêm kết quả vào danh sách
            danhSachKetQua.Add(ketQua);
        }

        // trả về toàn bộ danh sách kết quả
        return danhSachKetQua;
    }

    // kết thúc cuộc đua và chốt kết quả
    private void KetThucCuocDua()
    {
        // chỉ Host được kết thúc cuộc đua
        if (!HasStateAuthority) return;

        // không xử lý nếu cuộc đua đã kết thúc
        if (TrangThai != TrangThaiDua.DangDua) return;

        // cập nhật thứ hạng lần cuối
        CapNhatThuHang();

        // lấy danh sách toàn bộ xe Online
        var danhSachXe = Runner.GetAllBehaviours<QuanLyXeOnline>();

        // duyệt từng xe trong phòng
        foreach (var xe in danhSachXe)
        {
            // bỏ qua xe không hợp lệ
            if (xe == null || xe.Object == null ||
                !xe.Object.IsValid) continue;

            // chỉ xử lý xe thuộc quyền quản lý của Host
            if (!xe.HasStateAuthority) continue;

            // xử lý xe chưa hoàn thành cuộc đua
            if (!xe.DaVeDich)
            {
                // xác nhận trạng thái DNF
                xe.KhongHoanThanh = true;

                // không ghi nhận thời gian hoàn thành
                xe.TickHoanThanh = 0;
            }

            // khóa quyền điều khiển xe của người chơi
            xe.choPhepLai = false;
        }

        // dừng bộ đếm cập nhật thứ hạng
        boDemThuHang = TickTimer.None;

        // dừng bộ đếm kết thúc cuộc đua
        BoDemKetThuc = TickTimer.None;

        // chuyển toàn bộ cuộc đua sang trạng thái kết thúc
        TrangThai = TrangThaiDua.KetThuc;
    }

    // tính thời gian hoàn thành của người chiến thắng
    public float LayThoiGianChienThang()
    {
        // chưa có người chiến thắng
        if (NguoiChienThang == PlayerRef.None) return 0f;

        // tính số Tick từ lúc xuất phát đến khi về đích
        int soTick = TickVeDich - TickXuatPhat;

        // chuyển số Tick thành giây
        return Mathf.Max(0f, soTick * Runner.DeltaTime);
    }

    // kiểm tra người chơi hiện tại có chiến thắng hay không
    public bool LaNguoiChienThang()
    {
        // kiểm tra đối tượng mạng hợp lệ
        if (Object == null || !Object.IsValid) return false;

        // chưa có người chiến thắng
        if (NguoiChienThang == PlayerRef.None) return false;

        // so sánh người chiến thắng với người chơi hiện tại
        return NguoiChienThang == Runner.LocalPlayer;
    }

    // tính chiều dài các đoạn đường và toàn bộ vòng đua
    public void TinhChieuDaiDuongDua()
    {
        // kiểm tra số lượng Waypoint
        if (danhSachWaypoint == null || danhSachWaypoint.Length < 3)
        {
            Debug.LogError("Danh sách Waypoint không hợp lệ", this);
            return;
        }

        // lấy tổng số Waypoint
        int soDem = danhSachWaypoint.Length;

        // kiểm tra các Waypoint đã được gán đầy đủ
        for (int i = 0; i < soDem; i++)
        {
            if (danhSachWaypoint[i] == null)
            {
                Debug.LogError($"Thiếu Waypoint tại Element {i}", this);
                return;
            }
        }

        // khởi tạo mảng lưu chiều dài từng đoạn
        chieuDaiDoan = new float[soDem];

        // khởi tạo mảng lưu quãng đường tích lũy
        quangDuongTichLuy = new float[soDem];

        // đặt lại tổng chiều dài vòng đua
        tongChieuDaiVong = 0f;

        // duyệt từng Waypoint 
        for (int i = 0; i < soDem; i++)
        {
            // xác định Waypoint tiếp theo
            int diemTiepTheo = (i + 1) % soDem;

            // lưu quãng đường từ đầu vòng đến điểm hiện tại
            quangDuongTichLuy[i] = tongChieuDaiVong;

            // tính khoảng cách giữa 2 Waypoint
            chieuDaiDoan[i] = Vector3.Distance(
                danhSachWaypoint[i].position,
                danhSachWaypoint[diemTiepTheo].position
             );

            // cộng chiều dài đoạn đường vào tổng chiều dài
            tongChieuDaiVong += chieuDaiDoan[i];
        }
    }

    // tính quãng đường xe đã đi trên 1 đoạn đường
    public float TinhTienDoDoan(Vector3 viTriXe, int chiSoDoan)
    {
        // xác định Waypoint tiếp theo
        int diemTiepTheo = (chiSoDoan + 1) % danhSachWaypoint.Length;

        // lấy vị trí đầu đoạn đường
        Vector3 diemDau = danhSachWaypoint[chiSoDoan].position;

        // lấy vị trí cuối đoạn đường
        Vector3 diemCuoi = danhSachWaypoint[diemTiepTheo].position;

        // tính hướng của đoạn đường
        Vector3 huongDuong = (diemCuoi - diemDau).normalized;

        // tính Vector từ đầu đoạn đường đến xe
        Vector3 tuDauDenXe = viTriXe - diemDau;

        // chiếu vị trí xe lên hướng đoạn đường
        float tienDo = Vector3.Dot(tuDauDenXe, huongDuong);

        // giới hạn tiến độ trong chiều dài đoạn đường
        return Mathf.Clamp(tienDo, 0f, chieuDaiDoan[chiSoDoan]);
    }

    // xác định đoạn đường gần vị trí xe nhất
    private int TimDoanDuong(Vector3 viTriXe)
    {
        // kiểm tra dữ liệu đường đua
        if (chieuDaiDoan == null || tongChieuDaiVong <= 0f)
            return -1;

        // khởi tạo khoảng cách nhỏ nhất
        float khoangCachNhoNhat = float.MaxValue;

        // lưu chỉ số đoạn đường gần nhất
        int doanGanNhat = -1;

        // duyệt toàn bộ các đoạn đường
        for (int i = 0; i < danhSachWaypoint.Length; i++)
        {
            // bỏ qua đoạn đường không có chiều dài
            if (chieuDaiDoan[i] <= 0f) continue;

            // xác định Waypoint tiếp theo
            int diemTiepTheo = (i + 1) % danhSachWaypoint.Length;

            // lấy vị trí đầu và cuối đoạn đường
            Vector3 diemDau = danhSachWaypoint[i].position;
            Vector3 diemCuoi = danhSachWaypoint[diemTiepTheo].position;

            // tính hướng đoạn đường
            Vector3 huongDuong = (diemCuoi - diemDau).normalized;

            // tính tiến độ xe trên đoạn đường
            float tienDo = TinhTienDoDoan(viTriXe, i);

            // xác định điểm gần xe nhất trên đoạn đường
            Vector3 diemGanNhat = diemDau + huongDuong * tienDo;

            // tính bình phương khoảng cách từ xe đến đoạn đường
            float khoangCach = (viTriXe - diemGanNhat).sqrMagnitude;

            // cập nhật đoạn đường gần nhất
            if (khoangCach < khoangCachNhoNhat)
            {
                khoangCachNhoNhat = khoangCach;
                doanGanNhat = i;
            }
        }

        // trả về chỉ số đoạn đường gần nhất
        return doanGanNhat;
    }

    // tính tổng tiến độ của xe trong vòng đua hiện tại
    public float TinhTienDoVong(Vector3 viTriXe, int chiSoDoan)
    {
        // kiểm tra dữ liệu đường đua
        if (quangDuongTichLuy == null || tongChieuDaiVong <= 0f)
            return 0f;

        // kiểm tra chỉ số đoạn đường hợp lệ
        if (chiSoDoan < 0 || chiSoDoan >= quangDuongTichLuy.Length)
            return 0f;

        // lấy quãng đường tích lũy đến đầu đoạn hiện tại
        float quangDuong = quangDuongTichLuy[chiSoDoan];

        // tính tiến độ xe trên đoạn đường hiện tại
        float tienDoDoan = TinhTienDoDoan(viTriXe, chiSoDoan);

        // cộng tổng quãng đường xe đã di chuyển
        float tongTienDo = quangDuong + tienDoDoan;

        // giới hạn tiến độ trong phạm vi 1 vòng đua
        return Mathf.Clamp(tongTienDo, 0f, tongChieuDaiVong);
    }

    // cập nhật đoạn đường dựa trên vị trí hiện tại của xe
    public int CapNhatDoanDuong(Vector3 viTriXe, int doanHienTai)
    {
        // kiểm tra dữ liệu đường đua
        if (chieuDaiDoan == null || tongChieuDaiVong <= 0f)
            return -1;

        // lấy tổng số đoạn đường
        int soDoan = danhSachWaypoint.Length;

        // tìm toàn bộ đường đua khi chưa xác định được đoạn hiện tại
        if (doanHienTai < 0 || doanHienTai >= soDoan)
            return TimDoanDuong(viTriXe);

        // khởi tạo đoạn đường gấn nhất
        int doanGanNhat = doanHienTai;

        // khỏi tạo khoảng cách nhỏ nhất
        float khoangCachNhoNhat = float.MaxValue;

        // kiểm tra đoạn hiện tại và 2 đoạn liền kề
        for (int i = -1; i <= 1; i++)
        {
            // tính chỉ số đoạn đường cần kiểm tra
            int chiSo = (doanHienTai + i + soDoan) % soDoan;

            // bỏ qua đoạn đường không có chiều dài
            if (chieuDaiDoan[chiSo] <= 0f) continue;

            // xác định Waypoint tiếp theo
            int diemTiepTheo = (chiSo + 1) % soDoan;

            // lấy vị trí đầu và cuối đoạn đường
            Vector3 diemDau = danhSachWaypoint[chiSo].position;
            Vector3 diemCuoi = danhSachWaypoint[diemTiepTheo].position;

            // tính hướng đoạn đường
            Vector3 huongDuong = (diemCuoi - diemDau).normalized;

            // tính tiến độ trên đoạn đường
            float tienDo = TinhTienDoDoan(viTriXe, chiSo);

            // xác định điểm gần xe nhất trên đoạn đường
            Vector3 diemGanNhat = diemDau + huongDuong * tienDo;

            // tính bình phương khoảng cách đến xe
            float khoangCach = (viTriXe - diemGanNhat).sqrMagnitude;

            // ưu tiên đoạn hiện tại nếu khoảng cách bằng nhau
            if (khoangCach < khoangCachNhoNhat ||
                (khoangCach == khoangCachNhoNhat && chiSo == doanHienTai))
            {
                khoangCachNhoNhat = khoangCach;
                doanGanNhat = chiSo;
            }
        }

        // trả về đoạn đường phù hợp nhất
        return doanGanNhat;
    }

    // xác định tiến độ của vạch đích trên đường đua
    private void TinhTienDoVachDich()
    {
        // kiểm tra tham chiếu vạch đích
        if (vachDich == null)
        {
            Debug.LogError("Chưa gán vạch đích", this);
            return;
        }

        // tìm đoạn đường chứa vạch đích
        int doanVachDich = TimDoanDuong(vachDich.position);

        // kiểm tra đoạn đường hợp lệ
        if (doanVachDich < 0)
        {
            Debug.LogError("Không xác định được đoạn đường của vạch đích", this);
            return;
        }

        // tính quãng đường từ Waypoint đầu tiên đến vạch đích
        tienDoVachDich = TinhTienDoVong(
            vachDich.position,
            doanVachDich
        );
    }

    // quy đổi tiến độ xe theo vị trí vạch đích thực tế
    public float TinhTienDoThucTe(Vector3 viTriXe, int chiSoDoan)
    {
        // kiểm tra dữ liệu đường đua
        if (tongChieuDaiVong <= 0f || chieuDaiDoan == null)
            return 0f;

        // kiểm tra chỉ số đoạn đường
        if (chiSoDoan < 0 || chiSoDoan >= chieuDaiDoan.Length)
            return 0f;

        // tính tiến độ ban đầu theo danh sách Waypoint
        float tienDoGoc = TinhTienDoVong(viTriXe, chiSoDoan);

        // trừ khoảng cách từ Waypoint đầu tiên đến vạch đích
        float tienDoThucTe = tienDoGoc - tienDoVachDich;

        // quy đổi tiến độ trong phạm vi 1 vòng đua
        return Mathf.Repeat(tienDoThucTe, tongChieuDaiVong);
    }

    // tính tiến độ xe khi chưa vượt qua vạch xuất phát
    public float TinhTienDoXuatPhat(Vector3 viTriXe)
    {
        // kiểm tra tham chiếu vạch đích
        if (vachDich == null) return 0f;

        // tính Vector từ vạch xuất phát đến xe
        Vector3 tuVachDenXe = viTriXe - vachDich.position;

        // chiếu vị trí xe lên hướng xuất phát
        float khoangCach = Vector3.Dot(
            tuVachDenXe,
            vachDich.forward
        );

        // giới hạn tiến độ tối đa bằng 0 trước khi xuất phát
        return Mathf.Min(khoangCach, 0f);
    }

    // tính thứ hạng của toàn bộ người chơi trong phóng
    private void CapNhatThuHang()
    {
        // chỉ Host được tính thứ hạng
        if (!HasStateAuthority) return;

        // chỉ cập nhật khi cuộc đua đang diễn ra
        if (TrangThai != TrangThaiDua.DangDua) return;

        // lấy danh sách toàn bộ xe Online
        var danhSachXe = Runner.GetAllBehaviours<QuanLyXeOnline>();

        // duyệt từng xe cần tính thứ hạng
        foreach (var xe in danhSachXe)
        {
            // bỏ qua xe không hợp lệ
            if (xe == null || xe.Object == null ||
                !xe.Object.IsValid || !xe.HasStateAuthority) continue;

            // bỏ qua xe không có người điều khiển
            if (xe.Object.InputAuthority == PlayerRef.None) continue;

            // khởi tạo thứ hạng đầu tiên
            int thuHang = 1;

            // so sánh với những xe còn lại
            foreach (var xeKhac in danhSachXe)
            {
                // bỏ qua xe không hợp lệ
                if (xeKhac == null || xeKhac.Object == null ||
                    !xeKhac.Object.IsValid) continue;

                // không so sánh với chính mình
                if (xeKhac == xe) continue;

                // bỏ qua xe không có người điều khiển
                if (xeKhac.Object.InputAuthority == PlayerRef.None)
                    continue;

                // tăng thứ hạng nếu có xe dừng trước
                if (xeKhac.DungTruocXe(xe, NguoiChienThang))
                {
                    thuHang++;
                }
            }

            // đồng bộ thứ hạng của xe đến các Client
            xe.ThuHang = thuHang;
        }
    }

    // tính thời gian hoàn thành của từng người chơi
    public float LayThoiGianHoanThanh(QuanLyXeOnline xe)
    {
        // kiểm tra hệ thống cuộc đua hợp lệ
        if (Object == null || !Object.IsValid) return 0f;

        // kiểm tra xe hợp lệ
        if (xe == null || xe.Object == null || !xe.Object.IsValid)
            return 0f;

        // xe chưa hoàn thành cuộc đua
        if (!xe.DaVeDich || xe.KhongHoanThanh) return 0f;

        // tính số Tick từ lúc xuất phát đến khi xe về đích
        int soTick = xe.TickHoanThanh - TickXuatPhat;

        // chuyển số Tick thành giây
        return Mathf.Max(0f, soTick * Runner.DeltaTime);
    }

    // cập nhật giao diện đếm ngược theo thời gian mạng
    public void CapNhatDemNguoc()
    {
        // kiểm tra giao diện
        if (chuDemNguoc == null || nhomDemNguoc== null) return;

        // lấy thời gian còn lại của bộ đếm
        float thoiGianConLai = BoDem.RemainingTime(Runner) ?? 0f;

        // hiện thị hiệu ứng đếm ngược
        if (TrangThai == TrangThaiDua.DemNguoc)
        {
            // bật nhóm giao diện
            nhomDemNguoc.SetActive(true);

            // tính số đếm hiện tại
            int soDem = Mathf.Max(1, Mathf.CeilToInt(thoiGianConLai));

            // cập nhật nội dung đếm ngược
            chuDemNguoc.text = soDem.ToString();

            // tính thời gian đã trôi qua của mỗi số
            float thoiGianHieuUng = soDem - thoiGianConLai;

            // cập nhật Timeline đếm ngược
            CapNhatHieuUng(hieuUngDemNguoc, thoiGianHieuUng);
            
            return;
        }

        // hiện thị hiệu ứng xuất phát
        if (TrangThai == TrangThaiDua.DangDua && thoiGianConLai > 0f)
        {
            // bật nhóm giao diện
            nhomDemNguoc.SetActive(true);

            // hiện thị chữ GO
            chuDemNguoc.text = "GO";

            // tính thời gian đã trôi qua khi xuất phát
            float thoiGianHieuUng = thoiGianHienGO - thoiGianConLai;

            // cập nhật Timeline xuất phát
            CapNhatHieuUng(hieuUngXuatPhat, thoiGianHieuUng);

            return;
        }

        // dừng và đặt lại hiệu ứng hiện tại
        if (hieuUngHienTai != null)
        {
            hieuUngHienTai.Stop();
            hieuUngHienTai = null;

            // khôi phục màu chữ mặc định
            chuDemNguoc.color = Color.white;
        }

        // ẩn toàn bộ giao diện đếm ngược
        nhomDemNguoc.SetActive(false);
    }

    // cập nhật hiệu ứng theo thời gian mạng
    public void CapNhatHieuUng(PlayableDirector hieuUng, float thoiGian)
    {
        // dừng xử lý nếu chưa gán Timeline
        if (hieuUng == null) return;

        // kiểm tra khi chuyển sang hiệu ứng khác
        if (hieuUngHienTai != hieuUng)
        {
            // dừng hiệu ứng trước đó
            if (hieuUngHienTai != null)
            {
                hieuUngHienTai.Stop();
            }

            // lưu hiệu ứng mới
            hieuUngHienTai = hieuUng;

            // khôi phục màu chữ mặc định
            chuDemNguoc.color = Color.white;
        }

        // giới hạn thời gian trong phạm vi Timeline
        hieuUng.time = Mathf.Clamp(thoiGian, 0f, (float)hieuUng.duration);

        // cập nhật hiệu ứng tại thời điểm tương ứng
        hieuUng.Evaluate();
    }

    // cập nhật giao diện Multiplayer khi trạng thái cuộc đua thay đổi
    public void CapNhatGiaoDienMultiplayer()
    {
        // kiểm tra hệ thống quản lý mạng
        if (quanLyNetwork == null) return;

        // không xử lý nếu trạng thái chưa thay đổi
        if (trangThaiTruoc == TrangThai) return;

        // ẩn giao diện khi bắt đầu đếm ngược
        if (TrangThai == TrangThaiDua.DemNguoc)
        {
            quanLyNetwork.HienGiaoDien(false);
        }

        // hiện lại giao diện khi hủy đếm ngược
        if (TrangThai == TrangThaiDua.ChoSanSang &&
            trangThaiTruoc == TrangThaiDua.DemNguoc)
        {
            quanLyNetwork.HienGiaoDien(true);
        }

        // lưu trạng thái hiện tại
        trangThaiTruoc = TrangThai;
    }
}
