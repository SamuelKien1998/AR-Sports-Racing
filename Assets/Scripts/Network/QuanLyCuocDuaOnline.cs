using UnityEngine;
using Fusion;
using TMPro; // sử dụng hệ thống TextMeshProUGUI
using UnityEngine.Playables;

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

    // tính thời gian hoàn thành của từng người chơi
    public float LayThoiGianHoanThanh(QuanLyXeOnline xe)
    {
        // kiểm tra hệ thống cuộc đua hợp lệ
        if (Object == null || !Object.IsValid) return 0f;

        // kiểm tra xe hợp lệ
        if (xe == null || xe.Object == null || !xe.Object.IsValid)
            return 0f;

        // xe chưa hoàn thành cuộc đua
        if (!xe.DaVeDich) return 0f;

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
