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

    // đồng bộ thời điểm về đích của từng xe
    [Networked] public int TickHoanThanh { get; set; }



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

            // đặt lại thời điểm hoàn thành cuộc đua
            TickHoanThanh = 0;
        }

        // chỉ xử lý xe của người chơi trên máy hiện tại
        if (HasInputAuthority)
        {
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

            // ghi nhận thời điểm xe hoàn thành đủ 3 vòng
            TickHoanThanh = Runner.Tick.Raw;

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

    public override void FixedUpdateNetwork()
    {
        // dừng xử lý nếu không tìm thấy hệ thống vật lý xe
        if (dieuKhienXe == null) return;

        

        if (!HasStateAuthority) return;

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
