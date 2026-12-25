using UnityEngine;
using Fusion;

public class QuanLyXeOnline : NetworkBehaviour
{
    // lưu dữ liệu điều khiển nhận được qua mạng
    private DuLieuDieuKhienXe duLieuNhan;

    // tham chiếu đến hệ thống xử lý vật lý xe
    private DieuKhienXe dieuKhienXe;

    // tham chiếu hệ thống quản lý cuộc đua Online
    private QuanLyCuocDuaOnline cuocDuaOnline;

    // đếm số lần thiếu dữ liệu liên tiếp
    private int soLanThieuLienTiep = 0; 

    // đồng bộ tốc độ hiện tại của xe từ Host đến các Client
    [Networked] public float tocDoOnline { get; set; }

    // đồng bộ trạng thái sẵn sàng của từng người chơi
    [Networked] public NetworkBool SanSang { get; set; }

    // đồng bộ trạng thái cho phép người chơi điều khiển xe
    [Networked] public NetworkBool choPhepLai { get; set; }

    // đồng bộ số vòng đua đã hoàn thành
    [Networked] public int SoVongDaHoanThanh { get; set; }

    // xác nhận xe đã đi qua điểm giữa đường đua
    [Networked] public NetworkBool DaQuaDiemGiua { get; set; }

    // đồng bộ trạng thái hoàn thành cuộc đua
    [Networked] public NetworkBool DaVeDich { get; set; }

    // đồng bộ trạng thái không hoàn thành cuộc đua
    [Networked] public NetworkBool KhongHoanThanh { get; set; }


    // đồng bộ thời điểm về đích của từng xe
    [Networked] public int TickHoanThanh { get; set; }

    // đồng bộ thứ hạng hiện tại của xe
    [Networked] public int ThuHang { get; set; }

    // lưu tiến độ của xe trong vòng đua hiện tại
    private float tienDoVongDua;

    // lưu chỉ số đoạn đường xe đang di chuyển
    private int doanDuongHienTai;

    // xác nhận xe đã vượt qua vạch xuất phát lần đầu
    private bool daQuaVachXuatPhat;


    // khởi tạo các tham chiếu cần thiết của xe Online
    private void Awake()
    {
        // lấy thành phần điều khiển vật lý trên cùng đối tượng xe
        dieuKhienXe = GetComponent<DieuKhienXe>();

        // kiểm tra thành phần điều khiển vật lý xe
        if (dieuKhienXe == null)
        {
            // thông báo lỗi khi xe thiếu thành phần điều khiển
            Debug.LogError("Không tìm thấy DieuKhienXe trên xe Online!", this);
        }
    }

    // yêu cầu thay đổi trạng thái sẵn sàng của người chơi
    public void DoiSanSang()
    {
        // dừng xử lý nếu đối tượng mạng không hợp lệ
        if (Object == null || !Object.IsValid) return;

        // chỉ cho phép người chơi thay đổi trạng thái của chính mình
        if (!LaiXeCuaMinh()) return;

        // gửi trạng thái ngược lại đến Host
        RPC_DatSanSang(!SanSang);
    }

    // gửi yêu cầu thay đổi trạng thái sẵn sàng đến Host
    [Rpc(RpcSources.InputAuthority, RpcTargets.StateAuthority)]
    public void RPC_DatSanSang(bool trangThai)
    {
        // cập nhật trạng thái sẵn sàng của người chơi
        SanSang = trangThai;
    }

    // kiểm tra xe có thuộc quyền điều khiển của mình hay không
    public bool LaiXeCuaMinh()
    {
        return HasInputAuthority;
    }

    
    public override void Spawned()
    {
        // chỉ Host được khởi tạo dữ liệu vòng đua
        if (HasStateAuthority)
        {
            // tìm hệ thống quản lý cuộc đua trên Host
            cuocDuaOnline = FindFirstObjectByType<QuanLyCuocDuaOnline>();

            // chưa hoàn thành vòng đua nào
            SoVongDaHoanThanh = 0;

            // chưa đi qua điểm giữa đường đua
            DaQuaDiemGiua = false;

            // chưa hoàn thành cuộc đua
            DaVeDich = false;

            // khôi phục Layer va chạm ban đầu của xe
            CapNhatLayerXe(false);

            // đặt lại trạng thái không hoàn thành cuộc đua
            KhongHoanThanh = false;

            // đặt lại thời điểm hoàn thành cuộc đua
            TickHoanThanh = 0;

            // khởi tạo thứ hạng chưa được xác định
            ThuHang = 0;

            // đặt lại tiến độ vòng đua
            tienDoVongDua = 0f;

            // chưa xác định đoạn đường hiện tại
            doanDuongHienTai = -1;

            // xe chưa qua vạch xuất phát
            daQuaVachXuatPhat = false;
        }

        // chỉ xử lý xe của người chơi trên máy hiện tại
        if (HasInputAuthority)
        {
            // tìm giao diện về đích Online trong Scene
            GiaoDienVeDichOnline giaoDienVeDich =
                FindFirstObjectByType<GiaoDienVeDichOnline>();

            // truyền thông tin xe của người chơi hiện tại
            if (giaoDienVeDich != null)
            {
                giaoDienVeDich.DatXeTheoDoi(this);
            }

            // tìm hệ thống HUD trong Scene
            var hudVongDua = FindFirstObjectByType<QuanLyHUD>(
                FindObjectsInactive.Include);

            // gán xe online vào HUD
            if (hudVongDua != null)
            {
                hudVongDua.GanXeOnline(this);
            }
        }

        // tự động thiết lập vật lý khi xe được tạo trong phòng
        ThietLapVatLyXe();

        // dừng phương thức nếu đây không phải xe của mình
        if (!LaiXeCuaMinh()) return;

        // tìm hệ thống quản lý Multiplayer trong Scene
        QuanLyNetwork quanLyNetwork = FindFirstObjectByType<QuanLyNetwork>();
        
        // liên kết xe của người chơi với hệ thống sẵn sàng
        if (quanLyNetwork != null)
        {
            quanLyNetwork.DatXeCuaMinh(this);
        }

        // tìm hệ thống HUD trong Scene
        QuanLyHUD hud = FindFirstObjectByType<QuanLyHUD>();

        // liên kết HUD với xe của người chơi hiện tại
        if (hud != null)
        {
            hud.DatXeOnline(this);
        }

        // tìm hệ thống Camera theo xe trong Scene
        CameraTheoXe cameraTheoXe = FindFirstObjectByType<CameraTheoXe>();

        // dừng nếu không tìm thấy Camera theo xe
        if (cameraTheoXe == null)
        {
            Debug.LogWarning("Không tìm thấy Camera theo xe");
            return;
        }

        // gán xe của mình cho Camera theo dõi
        cameraTheoXe.DatXeTheoDoi(transform);

    }

    // xác nhận xe đã đi qua điểm giữa đường đua
    public void QuaDiemGiua()
    {
        // chỉ Host được xác nhận
        if (!HasStateAuthority) return;

        //không xử lý khi chưa được phép lái
        if (!choPhepLai) return;

        // không xử lý xe đã về đích
        if (DaVeDich) return;

        // không xác nhận lại trong cùng 1 vòng
        if (DaQuaDiemGiua) return;

        // xác nhận xe đã đi qua điểm giữa
        DaQuaDiemGiua = true;
    }

    // xác nhận xe đi qua vạch đích
    public void QuaVachDich()
    {
        // chỉ Host được xác nhận vòng đua
        if (!HasStateAuthority) return;

        // không xử lý khi chưa được phép lái
        if (!choPhepLai) return;

        // không xử lý khi xe đã về đích
        if (DaVeDich) return;

        // xác nhận xe đã vượt qua vạch xuất phát
        daQuaVachXuatPhat = true;

        // xe phải đi qua điểm giữa trước
        if (!DaQuaDiemGiua) return;

        // cộng 1 vòng đua hợp lệ
        SoVongDaHoanThanh++;

        // đặt lại điều kiện cho vòng tiếp
        DaQuaDiemGiua = false;

        // xác nhận hoàn thành cuộc đua
        if (SoVongDaHoanThanh >= 3)
        {
            DaVeDich = true;

            // chuyển Layer để không cản trở xe đang đua
            CapNhatLayerXe(true);

            // ghi nhận thời điểm xe hoàn thành đủ 3 vòng
            TickHoanThanh = Runner.Tick.Raw;

            // khóa điều khiển và tự động phanh khi xe về đích
            choPhepLai = false;

            // kiểm tra hệ thống quản lý cuộc đua
            if (cuocDuaOnline != null &&
                cuocDuaOnline.Object != null &&
                cuocDuaOnline.Object.IsValid)
            {
                // gửi thông tin xe để xác nhận người chiến thắng
                cuocDuaOnline.XacNhanChienThang(this);
            }
        }
    }

    // cập nhật Layer va chạm theo trạng thái xe
    private void CapNhatLayerXe(bool daVeDich)
    {
        // lấy Layer của xe đang đua
        int layerXe = LayerMask.NameToLayer("Xe Online");

        // lấy Layer của xe đã về đích
        int layerVeDich = LayerMask.NameToLayer("Xe Đã Về Đích");

        // kiểm tra 2 Layer đã tồn tại
        if (layerXe == -1 || layerVeDich == -1)
        {
            Debug.LogError("Không tìm thấy Layer của xe Online!", this);
            return;
        }

        // xác định Layer cần chuyển
        int layerMoi = daVeDich ? layerVeDich : layerXe;

        // lấy toàn bộ Collider trên xe và các đối tượng con
        Collider[] danhSachCollider = GetComponentsInChildren<Collider>(true);

        // duyệt từng Collider
        foreach (var vaCham in danhSachCollider)
        {
            // lấy Layer hiện tại
            int layerHienTai = vaCham.gameObject.layer;

            // chỉ xử lý các Layer va chạm của xe
            if (layerHienTai == layerXe || layerHienTai == layerVeDich)
            {
                vaCham.gameObject.layer = layerMoi;
            }
        }
    }

    // cập nhật tiến độ di chuyển của xe trong vòng đua
    private void CapNhatTienDoXe()
    {
        // chỉ Host được tính tiến độ
        if (!HasStateAuthority) return;

        // không cập nhật khi chưa xuất phát hoặc đã về đích
        if (!choPhepLai || DaVeDich) return;

        // kiểm tra hệ thống quản lý cuộc đua
        if (cuocDuaOnline == null ||
            cuocDuaOnline.Object == null ||
            !cuocDuaOnline.Object.IsValid) return;

        // lấy vị trí hiện tại của xe
        Vector3 viTriXe = transform.position;

        // tính tiến độ khi xe chưa vượt qua vạch xuất phát
        if (!daQuaVachXuatPhat)
        {
            tienDoVongDua = cuocDuaOnline.TinhTienDoXuatPhat(viTriXe);

            // chưa cần tính tiến độ theo Waypoint
            return;
        }

        // xác định đoạn đường xe đang di chuyển
        doanDuongHienTai = cuocDuaOnline.CapNhatDoanDuong(
            viTriXe,
            doanDuongHienTai
         );

        // dừng xử lý nếu chưa tìm được đoạn đường
        if (doanDuongHienTai < 0) return;

        // tính tiến độ theo vạch xuất phát thực tế
        tienDoVongDua = cuocDuaOnline.TinhTienDoThucTe(
            viTriXe,
            doanDuongHienTai
        );

        
       
    }

    // kiểm tra xe hiện tại có đứng trước xe khác hay không?
    public bool DungTruocXe(QuanLyXeOnline xeKhac, PlayerRef nguoiThang)
    {
        // không so sánh với chính mình
        if (xeKhac == null || xeKhac == this) return false;

        // lấy định danh của 2 người chơi
        PlayerRef nguoiChoi = Object.InputAuthority;
        PlayerRef nguoiChoiKhac = xeKhac.Object.InputAuthority;

        // ưu tiên người chiến thắng đã được Host xác nhận
        if (nguoiThang != PlayerRef.None)
        {
            if (nguoiChoi == nguoiThang) return true;
            if (nguoiChoiKhac == nguoiThang) return false;
        }

        // ưu tiên xe đã về đích
        if (DaVeDich && !xeKhac.DaVeDich) return true;
        if (!DaVeDich && xeKhac.DaVeDich) return false;

        // so sánh thòi điểm về đích của 2 xe
        if (DaVeDich && xeKhac.DaVeDich)
        {
            if (TickHoanThanh != xeKhac.TickHoanThanh)
                return TickHoanThanh < xeKhac.TickHoanThanh;
        }
        else
        {
            // ưu tiên xe hoàn thành nhiều vòng hơn
            if (SoVongDaHoanThanh != xeKhac.SoVongDaHoanThanh)
                return SoVongDaHoanThanh > xeKhac.SoVongDaHoanThanh;

            // so sánh tiến độ khi 2 xe cùng vòng
            if (tienDoVongDua != xeKhac.tienDoVongDua)
                return tienDoVongDua > xeKhac.tienDoVongDua;
        }

        // phân định thứ hạng khi 2 xe có kết quả bằng nhau
        return nguoiChoi.PlayerId < nguoiChoiKhac.PlayerId;
    }

    public override void FixedUpdateNetwork()
    {
        // dừng xử lý nếu không tìm thấy hệ thống vật lý xe
        if (dieuKhienXe == null) return;

        

        if (!HasStateAuthority) return;

        // cập nhật tiến độ xe phục vụ tính thứ hạng
        CapNhatTienDoXe();

        // khóa điều khiển khi chưa được phép xuất phát
        if (!choPhepLai)
        {
            // xóa dữ liệu điều khiển cũ
            duLieuNhan = default;

            // đặt lại số lần thiếu dữ liệu liên tiếp
            soLanThieuLienTiep = 0;

            // ngắt ga, giữ phành tối đa và đưa bánh xe về hướng thẳng
            dieuKhienXe.DatDieuKhienOnline(0f, 1f, 0f);

            // tiếp tục đồng bộ tốc độ thực tế của xe
            tocDoOnline = dieuKhienXe.LayTocDo();

            // bỏ qua dữ liệu điều khiển của người chơi
            return;
        }

        // lấy dữ liệu điều khiển của người chơi tương ứng
        if (GetInput<DuLieuDieuKhienXe>(out DuLieuDieuKhienXe duLieu))
        {
            // đặt lại bộ đếm khi nhận được dữ liệu điều khiển
            soLanThieuLienTiep = 0;

            // giới hạn giá trị ga nhận được
            duLieuNhan.ga = GioiHanGiaTri(duLieu.ga, 0f, 1f);

            // giới hạn giá trị phanh nhận được
            duLieuNhan.phanh = GioiHanGiaTri(duLieu.phanh, 0f, 1f);

            // giới hạn giá trị đánh lái nhận được
            duLieuNhan.danhLai = GioiHanGiaTri(duLieu.danhLai, -1f, 1f);
        }
        else
        {

           

            // tăng số lần thiếu dữ liệu liên tiếp
            soLanThieuLienTiep++;

            // chỉ xóa dữ liệu điều khiển khi thiếu quá 4 nhịp mạng liên tiếp
            if (soLanThieuLienTiep > 4)
            {
                // ngắt ga, phanh và đánh lái khi mất dữ liệu kéo dài
                duLieuNhan = default;
            }

            
        }

        // truyền dữ liệu điều khiển đã kiểm tra vào hệ thống vật lý xe
        dieuKhienXe.DatDieuKhienOnline(duLieuNhan.ga, duLieuNhan.phanh, duLieuNhan.danhLai);

        // cập nhật tốc độ thực tế của xe để đồng bộ qua mạng
        tocDoOnline = dieuKhienXe.LayTocDo();
        

       
    }

    // xử lý vật lý xe Online theo nhịp vật lý của Unity
    public void FixedUpdate()
    {
        // dừng xử lý khi đối tượng mạng chưa sẵn sàng
        if (Object == null || !Object.IsValid) return;

        // chỉ cho phép Host xử lý vật lý
        if (!HasStateAuthority) return;

        // dừng xử lý nếu thiếu hệ thống điều khiển xe
        if (dieuKhienXe == null) return;

        // thực hiện vật lý xe theo nhịp cố định của Unity
        dieuKhienXe.XuLyVatLyXe();
    }

    // thiết lập trạng thái vật lý xe theo quyền quản lý mạng
    public void ThietLapVatLyXe()
    {
        // lấy Rigibody ủa xe hiện tại
        Rigidbody rb = GetComponent<Rigidbody>();

        // dừng xử lý nếu xe không có Rigibody
        if (rb == null) return;

        // chỉ máy có quyền quản lý trạng thái mới xử lý vật lý
        rb.isKinematic = !HasStateAuthority;

        // chỉ sử dụng trọng lực trên máy có quyền quản lý trạng thái
        rb.useGravity = HasStateAuthority;

        // Host sử dụng nội suy vật lý, Client sử dụng nội suy mạng
        rb.interpolation = HasStateAuthority
            ? RigidbodyInterpolation.Interpolate
            : RigidbodyInterpolation.None;
    }

    public float GioiHanGiaTri(float giaTri, float min, float max)
    {
        // đưa giá trị không hợp lệ về 0
        if (float.IsNaN(giaTri) || float.IsInfinity(giaTri))
            return 0f;

        // giới hạn giá trị trong phạm vi cho phép
        return Mathf.Clamp(giaTri, min, max);
    }

    // trả về dữ liệu điều khiển đã được Host kiểm tra
    public DuLieuDieuKhienXe LayDuLieuNhan()
    {
        return duLieuNhan;
    }
}
