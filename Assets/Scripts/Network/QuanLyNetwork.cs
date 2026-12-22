using UnityEngine;
using Fusion;
using UnityEngine.SceneManagement;
using System.Threading.Tasks;
using TMPro;
using UnityEngine.UI;
using UnityEngine.InputSystem; // sử dụng hệ thống đầu vào mới của Unity
using UnityEngine.Playables; // sử dụng hệ thống điều khiển Timeline
using System.Collections; // sử dụng Coroutine để chờ hiệu ứng hoàn thành

public class QuanLyNetwork : MonoBehaviour
{
    public NetworkRunner mauRunner;
    public string tenPhong = "Đua xe thể thao";
    public int soNguoiToiDa = 6;

    [Header("Vị trí xuất phát")]
    public Transform[] viTriTaoXe; // danh sách vị trí xuất phát của người chơi


    [Header("Giao diện Multiplayer")]
    // tham chiếu đến bảng giao diện Multiplayer
    [SerializeField] private GameObject giaoDienMultiplayer;

    [Header("Hiệu ứng giao diện Multiplayer")]

    // điều khiển Timeline hiện giao diện
    [SerializeField] private PlayableDirector hieuUngHien;

    // diều khiển Timeline ẩn giao diện
    [SerializeField] private PlayableDirector hieuUngAn;

    // quản lý độ hiện thị  và tương tác
    [SerializeField] private CanvasGroup nhomGiaoDien;

    

    public TextMeshProUGUI trangThaiKetNoi;
    public Button nutTaoPhong;
    public Button nutThamGiaPhong;
    public TextMeshProUGUI soNguoiChoi;
    public Button nutRoiPhong;

    private NetworkRunner runner;
    private bool dangKetNoi;
    private float lanCapNhatTiep;
    private bool dangRoiPhong;
    private bool daKetNoi;
    private ThuThapDieuKhienXe thuThapDieuKhien; // tham chiếu đến hệ thống thu thập dữ liệu điều khiển

    // lưu trạng thái hiện thị mong muốn
    private bool dangHien = true;

    // xác định hiệu ứng đang chạy
    private bool dangChayHieuUng = false;


    private void Awake()
    {
        // lấy Component thu thập dữ liệu điều khiển
        thuThapDieuKhien = GetComponent<ThuThapDieuKhienXe>();

        // khởi tạo trạng thái hiện thị giao diện Multiplayer
        dangHien = true;
        dangChayHieuUng = false;

        // đảm bảo giao diện được bật khi khởi động
        if (giaoDienMultiplayer != null)
        {
            giaoDienMultiplayer.SetActive(true);
        }

        // khôi phục độ hiện thị ban đầu
        if (nhomGiaoDien != null)
        {
            nhomGiaoDien.alpha = 1f;
        }

        // cho phép người chơi tương tác với giao diện
        DatTuongTac(true);
    }

    // Update is called once per frame
    private void Update()
    {
        // chỉ cho phép ẩn hiện giao diện khi đã kết nối và không đang rời phòng
        if (daKetNoi && !dangRoiPhong && giaoDienMultiplayer != null)
        {
            // kiểm tra nguoi2 chơi vừa nhấn phìm Tab
            if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
            {
                // đảo ngược trạng thái hiện thị mong muốn của giao diện
                HienGiaoDien(!dangHien);
            }
        }

        // nếu chưa đến thời điểm cập nhật tiếp theo thì dừng phương thức
        if (Time.unscaledTime < lanCapNhatTiep) return;

        // lấy thời gian hiện tại cộng thêm 0,5 giây để hẹn lần cập nhật tiếp theo
        lanCapNhatTiep = Time.unscaledTime + 0.5f;

        // gọi phương thức đã viết để lấy dữ liệu phòng và hiện thị số người chơi
        CapNhatSoNguoiChoi();

        XuLyMatKetNoi();
    }

    public bool KhoiTaoRunner()
    {
        // khởi tạo NetworkRuuner từ Prefab khi đủ điều kiện
        if (mauRunner == null || runner != null) return false;

        // kiểm tra hệ thống thu thập dữ liệu điều khiể
        if (thuThapDieuKhien == null)
        {
            Debug.LogError("Thiếu hệ thống thu thập dữ liệu điều khiển xe");
            return false;
        }

        // kiểm tra số lượng vị trí xuất phát
        if (viTriTaoXe == null || viTriTaoXe.Length < soNguoiToiDa)
        {
            Debug.LogError("Không đủ vị trí xuất phát");
            return false;
        }

        // kiểm tra từng vị trí xuất phát
        for (int i = 0; i < soNguoiToiDa; i++)
        {
            if (viTriTaoXe[i] == null)
            {
                Debug.LogError($"Chưa gán vị trí xuất phát: {i + 1}");
                return false;
            }
        }

        // đặt lại dữ liệu điều khiển trước khi tạo NetworkRunner mới
        thuThapDieuKhien.DatLaiDuLieu();

        runner = Instantiate(mauRunner);

        // cho phép NetworkRunner cung cấp dữ liệu điều khiển của người chơi
        runner.ProvideInput = true;

        // lấy Script quản lý tạo xe từ NetworkRunner
        QuanLyTaoXe quanLyTaoXe = runner.GetComponent<QuanLyTaoXe>();

        // kiểm tra Script quản lý tạo xe
        if (quanLyTaoXe == null)
        {
            Debug.LogError("NetworkRunner thiếu QuanLyTaoXe");
            XoaRunner();
            return false;
        }

        // truyền danh sách vị trí xuất phát
        quanLyTaoXe.viTriTaoXe = viTriTaoXe;

        // lấy Component quản lý sự kiện mạng
        NetworkEvents suKienMang = runner.GetComponent<NetworkEvents>();

        // kiểm tra Component NetworkEvents
        if (suKienMang == null)
        {
            Debug.LogError("NetworkRunner thiếu NetworkEvents");
            XoaRunner();
            return false;
        }

        // đăng ký phương thức cung cấp dữ liệu điều khiển
        suKienMang.OnInput.AddListener(CungCapDuLieu);

        return true;
    }

    // xử lý kết nối Multiplayer theo vai trò Host hoặc Client
    public async Task KetNoi(GameMode cheDo)
    {
        // ngăn thực hiện nhiều yêu cầu kết nối cùng lúc
        if (dangKetNoi || runner != null) return;

        // đánh dấu hệ thống đang xử lý kết nối
        dangKetNoi = true;

        try
        {
            CapNhatTrangThai("Đang kết nối....", Color.yellow);
            CapNhatNut(false);

            // tạo NeworkRunner và dừng kết nối nếu khởi tạo thất bại
            if (!KhoiTaoRunner())
            {
                Debug.LogError("Không thể tạo NetworkRunner");
                return;
             }

            // lấy chỉ số Scene hiện tại trong danh sách Build
            int chiSoScene = SceneManager.GetActiveScene().buildIndex;

            // dừng kết nối nếu Scene không hợp lệ trong danh sách Build
            if (chiSoScene < 0 || chiSoScene >= SceneManager.sceneCountInBuildSettings)
            {
                Debug.LogError("Scene chưa được thêm vào danh sách Build");
                XoaRunner();
                return;
            }

            // tạo tham chiếu Scene đường đua cho Photon Fusion
            SceneRef sceneDua = SceneRef.FromIndex(chiSoScene);

            // tạo dữ liệu Scene đường đua cần đồng bộ qua mạng
            NetworkSceneInfo thongTinScene = new NetworkSceneInfo();
            thongTinScene.AddSceneRef(sceneDua, LoadSceneMode.Single);

            // lấy Component quản lý Scene từ NetworkRunner
            NetworkSceneManagerDefault quanLyScene = runner.GetComponent<NetworkSceneManagerDefault>();

            // dừng kết nối nếu NetworkRunner thiếu Component quản lý Scene
            if (quanLyScene == null)
            {
                Debug.LogError("NetworkRunner thiếu NetworkSceneManagerDefault");
                XoaRunner();
                return;
            }

            // chuẩn bị thông tin tạo hoặc tham gia phòng Multiplayer
            StartGameArgs thongTinKetNoi = new StartGameArgs
            {
                GameMode = cheDo,
                SessionName = tenPhong,
                PlayerCount = soNguoiToiDa,
                Scene = thongTinScene,
                SceneManager = quanLyScene,
                EnableClientSessionCreation = false
            };

            // thực hiện kết nối và chờ kết quả từ Photon
            StartGameResult ketQua = await runner.StartGame(thongTinKetNoi);

            if (ketQua.Ok)
            {
                // ghi nhận hệ thống đã kết nối thành công với phòng Multiplayer
                daKetNoi = true;
                Debug.Log("Kết nối Photon thành công");
                CapNhatTrangThai("Kết nối thành công", Color.green);

                // truyền giá trị True vào phương thức CapNhatNutRoiPhong để mở khóa nút rời phòng
                CapNhatNutRoiPhong(true);

                // tự động ẩn giao diện Multiplayer khi kết nối thành công
                HienGiaoDien(false);
            }
            else
            {
                Debug.LogError("Kết nối Photon thất bại: " + ketQua.ShutdownReason);

                XoaRunner();
            }
        }
        catch (System.Exception loi)
        {
            Debug.LogError("Lỗi kết nối Photon: " + loi.Message);

            XoaRunner();
        }
        finally
        {
            
            dangKetNoi = false;

            if (runner == null)
            {
                daKetNoi = false;
                CapNhatTrangThai("Kết nối thất bại", Color.red);
                CapNhatNut(true);
            }
        }
    }

   public async void TaoPhong()
    {
        await KetNoi(GameMode.Host);

    }

    public async void ThamGiaPhong()
    {
        await KetNoi(GameMode.Client);
    }

    // quản lý khả năng tương tác của giao diện Multiplayer
    public void DatTuongTac(bool choPhep)
    {
        // dừng xử lý nếu chưa gán Canvas Group
        if (nhomGiaoDien == null) return;

        // cho phép hoặc khóa tương tác với các nút
        nhomGiaoDien.interactable = choPhep;

        // cho phép hoặc ngăn giao diện chặn thao tác chuột
        nhomGiaoDien.blocksRaycasts = choPhep;
    }

    // xử lý trạng thái giao diện sau khi hiệu ứng kết thúc
    public void KetThucHieuUng(bool hien)
    {
        // xác nhận hiệu ứng đã kết thúc
        dangChayHieuUng = false;

        

        // chỉ cho phép tương tác khi giao diện đã hiện hoàn toàn
        DatTuongTac(hien);

        // tắt đối tượng giao diện sau khi hoàn thành hiệu ứng ẩn
        if (!hien && giaoDienMultiplayer != null)
        {
            giaoDienMultiplayer.SetActive(false);
        }

        // kiểm tra yêu cầu hiện thị mới khi hiệu ứng vừa kết thúc
        if (dangHien != hien)
        {
            // thực hiện yêu cầu hiện thị mới
            HienGiaoDien(dangHien);
        }
    }

    // phát hiệu ứng hiện hoặc ẩn giao diện Multiplayer
    public IEnumerator PhatHieuUng(bool hien)
    {
        // xác nhận đang phát hiệu ứng
        dangChayHieuUng = true;

        // khóa tương tác trong quá trình phát hiệu ứng
        DatTuongTac(false);

        // chọn Timeline tương ứng với trạng thái yêu cầu
        PlayableDirector hieuUng = hien ? hieuUngHien : hieuUngAn;

        // dừng Timeline trước đó để tránh xung đột
        hieuUngHien.Stop();
        hieuUngAn.Stop();

        // bật đối tượng giao diện để phát hoạt ảnh
        giaoDienMultiplayer.SetActive(true);

        // đưa Timeline về thời điểm bắt đầu
        hieuUng.time = 0;

        // áp dụng trạng thái đầu tiên của Timeline
        hieuUng.Evaluate();

        // bắt đầu phát hiệu ứng
        hieuUng.Play();

        // chờ Timeline phát hết thời lượng
        yield return new WaitForSecondsRealtime((float)hieuUng.duration);

        // xử lý trạng thái giao diện khi hiệu ứng kết thúc
        KetThucHieuUng(hien);
    }

    // điều khiển trạng thái ẩn và hiện giao diện Multiplayer
    public void HienGiaoDien(bool hien)
    {
        // dừng xử lý nếu chưa gán giao diện Multiplayer
        if (giaoDienMultiplayer == null) return;

        // lưu trạng thái hiện thị mong muốn
        dangHien = hien;

        // chờ hiệu ứng hiện tại hoàn thành 
        if (dangChayHieuUng) return;

        // bỏ qua nếu giao diện đã ở trạng thái yêu cầu
        if (giaoDienMultiplayer.activeSelf == hien) return;

        // sử dụng cách ẩn hiện trực tiếp nếu thiếu tham chiếu Timeline
        if (hieuUngHien == null || hieuUngAn == null || nhomGiaoDien == null)
        {
            giaoDienMultiplayer.SetActive(hien);
            DatTuongTac(hien);
            return;
        }

        // bắt đầu phát hiệu ứng giao diện
        StartCoroutine(PhatHieuUng(hien));
    }

    public void CapNhatTrangThai(string noiDung, Color mau)
    {
        if (trangThaiKetNoi == null) return;
        trangThaiKetNoi.text = noiDung;
        trangThaiKetNoi.color = mau;
    }

    public void CapNhatNut(bool choPhep)
    {
        if (nutTaoPhong != null)
        {
            nutTaoPhong.interactable = choPhep;
        }

        if (nutThamGiaPhong != null)
        {
            nutThamGiaPhong.interactable = choPhep;
        }
    }

    public void CapNhatSoNguoiChoi()
    {
        if (soNguoiChoi == null) return;

        if (runner == null || !runner.SessionInfo.IsValid)
        {
            soNguoiChoi.text = "Người chơi: --/--";
            return;
        }

        int hienTai = runner.SessionInfo.PlayerCount;
        int toiDa = runner.SessionInfo.MaxPlayers;
        soNguoiChoi.text = $"Người chơi: {hienTai}/{toiDa}";
    }

    // nhận giá trị cho phép để quyết định người chơi có được nhấn nút rời phòng hay không
    public void CapNhatNutRoiPhong(bool choPhep)
    {
        // dừng phương thức nếu Button chưa được tham chiếu
        if (nutRoiPhong == null) return;

        // mở khóa nút rời phòng
        nutRoiPhong.interactable = choPhep;
    }

    public async void RoiPhong()
    {
        // không thực hiện têu cầu rời phòng nếu:
        // đang thực hiện kết nối
        // đang thực hiện rời phòng
        // NetworkRunner không tồn tại
        if (dangKetNoi || dangRoiPhong || runner == null) return;

        // xác nhận hệ thống đang xử lý yêu cầu rời phòng, tránh giử nhiều yêu cầu cùng lúc
        dangRoiPhong = true;

        try
        {
            CapNhatTrangThai("Đang rời phòng......", Color.yellow);
            CapNhatNutRoiPhong(false);

            // runner.Shutdown thực hiện quá trình ngắt kết nối và kết thúc hoạt động của NetworkRunner
            await runner.Shutdown();

            runner = null;
            daKetNoi = false;

            // hiện lại giao diện Multiplayer khi rời phòng
            HienGiaoDien(true);

            // thay đổi nội dung thông báo 
            CapNhatTrangThai("Đã rời phòng", Color.gray);

            // cho phép người chơi tạo phòng hoặc tham gia phòng trở lại
            CapNhatNut(true);
            CapNhatSoNguoiChoi();

        }
        catch (System.Exception loi)
        {
            Debug.LogError("Lỗi khi rời phòng: " + loi.Message);
            CapNhatTrangThai("Lỗi khi rời phòng", Color.red);

            if (runner != null && runner.IsRunning)
            {
                CapNhatNutRoiPhong(true);
            }
            else
            {
                XoaRunner();
                daKetNoi = false;
                CapNhatNutRoiPhong(false);
                CapNhatNut(true);
                CapNhatSoNguoiChoi();
            }
        }
        finally
        {
            dangRoiPhong = false;
        }
    }

    public bool KiemTraMatKetNoi()
    {
        if (!daKetNoi || dangKetNoi || dangRoiPhong)
            return false;

        return runner == null || runner.IsShutdown;
    }


    public void XuLyMatKetNoi()
    {
        // dừng phương thức nếu không phát hiên mất kết nối
        if (!KiemTraMatKetNoi()) return;

        // xác nhận người chơi không còn kết nối
        daKetNoi = false;

        XoaRunner();

        // hiện lại giao diện Multiplayer khi mất kết nối
        HienGiaoDien(true);

        // hiện thị thông báo mất kết nối
        CapNhatTrangThai("Mất kết nối", Color.red);

        // mở khóa nút tạo phòng và tham gia phòng
        CapNhatNut(true);

        // khóa nút rời phòng
        CapNhatNutRoiPhong(false);

        // đặt số người chơi về --/--
        CapNhatSoNguoiChoi();

        // hiện thị cảnh báo trong Console
        Debug.LogWarning("Đã mất kết nối Multiplayer");
    }

    public void XoaRunner()
    {
        if (runner != null)
        {
            Destroy(runner.gameObject);
        }

        runner = null;
    }

    public void CungCapDuLieu(NetworkRunner runnerHienTai, NetworkInput input)
    {
        // chỉ cung cấp dữ liệu cho NetworkRunner hiện tại
        if (runnerHienTai != runner || thuThapDieuKhien == null) return;

        // lấy toàn bộ dữ liệu điều khiển của người chơi
        DuLieuDieuKhienXe duLieu = thuThapDieuKhien.LayDuLieu();

        // cung cấp dữ liệu điều khiển cho Photon Fusion
        input.Set(duLieu);
    }
}
