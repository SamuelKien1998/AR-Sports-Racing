using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using Fusion;

public class QuanLySceneOnline : MonoBehaviour
{
    [Header("Hệ thống cuộc đua Online")]
    [SerializeField] private QuanLyCuocDuaOnline cuocDuaOnline;

    [Header("Tên Scene")]
    [SerializeField] private string tenSceneKetQua = "Kết Quả Cuộc Đua Online";

    // lưu danh sách thành tích của người chơi
    private List<DuLieuKetQuaOnline> danhSachKetQua;

    // lưu mã định danh người chơi hiện tại
    private PlayerRef nguoiChoiHienTai;

    // kiểm tra quá trình tải Scene
    private bool dangTaiScene;

    // kiểm tra quá trình đóng Scene
    private bool dangDongScene;

    // kiểm tra kết quả đã được chuyển sang giao diện
    private bool daHienKetQua;

    // kiểm tra Scene kết quả đã được tải hay chưa
    private bool DaTaiSceneKetQua()
    {
        // tìm Scene kết quả theo tên
        Scene sceneKetQua = SceneManager.GetSceneByName(tenSceneKetQua);

        // kiểm tra Scene tồn tại và đã tải hoàn tất
        return sceneKetQua.IsValid() && sceneKetQua.isLoaded;
    }

    // lưu dữ liệu kết quả trước khi tải màn chơi
    private bool LuuDuLieuKetQua()
    {
        // kiểm tra hệ thống cuộc đua
        if (cuocDuaOnline == null ||
            cuocDuaOnline.Object == null ||
            !cuocDuaOnline.Object.IsValid)
            return false;

        // kiểm tra hệ thống mạng
        if (cuocDuaOnline.Runner == null ||
            !cuocDuaOnline.Runner.IsRunning)
            return false;

        // lấy danh sách thành tích của toàn bộ người chơi
        danhSachKetQua = cuocDuaOnline.LayDanhSachKetQua();

        // kiểm tra danh sách kết quả hợp lệ
        if (danhSachKetQua == null || danhSachKetQua.Count == 0)
            return false;

        // lưu mã định danh người chơi hiện tại
        nguoiChoiHienTai = cuocDuaOnline.Runner.LocalPlayer;

        // xác nhận lưu dữ liệu thành công
        return true;
    }

    // tìm giao diện quản lý kết quả trong màn chơi kết quả
    private GiaoDienKetQuaOnline TimGiaoDienKetQua()
    {
        // lấy thông tin màn chơi kết quả
        Scene sceneKetQua = SceneManager.GetSceneByName(tenSceneKetQua);

        // kiểm tra màn chơi đã được tải hoàn tất
        if (!sceneKetQua.IsValid() || !sceneKetQua.isLoaded)
            return null;

        // lấy danh sách các đối tượng gốc
        GameObject[] danhSachDoiTuong = sceneKetQua.GetRootGameObjects();

        // duyệt qua từng đối tượng gốc
        foreach (GameObject doiTuong in danhSachDoiTuong)
        {
            // tìm thành phần quản lý giao diện kết quả
            GiaoDienKetQuaOnline giaoDien =
                doiTuong.GetComponentInChildren<GiaoDienKetQuaOnline>();

            // trả về giao diện nếu tìm thấy
            if (giaoDien != null)
                return giaoDien;
        }

        // trả về rỗng nếu không tìm thấy giao diện
        return null;
    }

    // truyền dữ liệu sang giao diện kết quả
    private void TruyenDuLieuKetQua()
    {
        // ngăn truyền dữ liệu khi đã hiện thị hoặc đang đóng màn hình
        if (daHienKetQua || dangDongScene) return;

        // kiểm tra danh sách kết quả
        if (danhSachKetQua == null || danhSachKetQua.Count == 0)
            return;

        // tìm giao diện trong cảnh kết quả
        GiaoDienKetQuaOnline giaoDien = TimGiaoDienKetQua();

        // thông báo lỗi nếu không tìm thấy giao diện
        if (giaoDien == null)
        {
            Debug.LogError("Không tìm thấy giao diện kết quả Online", this);
            return;
        }

        // truyền thành tích và thông tin người chơi hiện tại
        giaoDien.NhanKetQua(danhSachKetQua, nguoiChoiHienTai);

        // đánh dấu đã truyền dữ liệu
        daHienKetQua = true;
    }

    private void Update()
    {
        // bỏ qua khi đang tải hoặc đóng màn hình
        if (dangTaiScene || dangDongScene) return;

        // kiểm tra hệ thống cuộc đua còn hợp lệ
        if (cuocDuaOnline == null ||
            cuocDuaOnline.Object == null ||
            !cuocDuaOnline.Object.IsValid ||
            cuocDuaOnline.Runner == null ||
            !cuocDuaOnline.Runner.IsRunning)
        {
            // đóng màn hình kết quả khi mất kết nối
            if (daHienKetQua || DaTaiSceneKetQua())
                StartCoroutine(DongSceneKetQua());

            return;
        }

        // kiểm tra cuộc đua đã kết thúc
        if (cuocDuaOnline.TrangThai ==
            QuanLyCuocDuaOnline.TrangThaiDua.KetThuc)
        {
            // ngăn hiện thị kết quả nhiều làn
            if (daHienKetQua) return;

            // lưu dữ liệu trước khi tải màn hình kết quả
            if (!LuuDuLieuKetQua()) return;

            // bắt đầu tải màn hình kết quả
            StartCoroutine(TaiSceneKetQua());
        }
        else
        {
            // đóng màn hình kết quả khi cuộc đua được bắt đầu lại
            if (daHienKetQua || DaTaiSceneKetQua())
                StartCoroutine(DongSceneKetQua());
        }
    }

    // tải cảnh kết quả mà vẫn giữ nguyên cảnh đua xe chính
    private IEnumerator TaiSceneKetQua()
    {
        // ngăn tải trùng hoặc tải khi đang đóng cảnh
        if (dangTaiScene || dangDongScene) yield break;

        // đánh dấu đang tải cảnh
        dangTaiScene = true;

        // chỉ tải nếu cảnh kết quả chưa được mở
        if (!DaTaiSceneKetQua())
        {
            // bắt đầu tải cảnh theo chế độ bổ sung
            AsyncOperation quaTrinhTai = SceneManager.LoadSceneAsync(
                tenSceneKetQua, LoadSceneMode.Additive);

            // kiểm tra quá trình tải có được khởi tạo hay không
            if (quaTrinhTai == null)
            {
                Debug.LogError("Không thể tải cảnh kết quả Onine");
                dangTaiScene = false;
                yield break;
            }

            // chờ Unity tải cảnh hoàn tất
            yield return quaTrinhTai;
        }

        // đánh dấu đã kết thúc quá trình tải
        dangTaiScene = false;

        // truyền dữ liệu sau khi cảnh đã tải hoàn tất
        TruyenDuLieuKetQua();
    }

    // đóng màn hình kết quả và khôi phục trạng thái
    private IEnumerator DongSceneKetQua()
    {
        // ngăn đóng màn hình nhiều lần
        if (dangDongScene) yield break;

        // đánh dấu đang dóng màn hình
        dangDongScene = true;

        // chờ quá trình tải màn hình hoàn tất
        while (dangTaiScene)
            yield return null;

        // kiểm tra màn hình kết quả đã được tải
        if (DaTaiSceneKetQua())
        {
            // bắt đầu đóng màn hình kết quả
            AsyncOperation quaTrinhDong =
                SceneManager.UnloadSceneAsync(tenSceneKetQua);

            // chờ quá trình đóng hoàn tất
            if (quaTrinhDong != null)
                yield return quaTrinhDong;

            // kiểm tra màn hình đã đóng thành công
            if (DaTaiSceneKetQua())
            {
                Debug.LogError("Không thể đóng màn hình kết quả Online", this);
                dangDongScene = false;
                yield break;
            }
        }

        // xóa dữ liệu thành tích cữ
        danhSachKetQua = null;

        // đặt lại mã định danh người
        nguoiChoiHienTai = PlayerRef.None;

        // khôi phục trạng thái hiện tại
        daHienKetQua = false;

        // kết thúc quá trình đóng màn hình
        dangDongScene = false;
    }
}
