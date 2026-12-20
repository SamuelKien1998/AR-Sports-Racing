using UnityEngine;
using Fusion;

public class QuanLyXeOnline : NetworkBehaviour
{
    // lưu dữ liệu điều khiển nhận được qua mạng
    private DuLieuDieuKhienXe duLieuNhan;

    


    // kiểm tra xe có thuộc quyền điều khiển của mình hay không
    public bool LaiXeCuaMinh()
    {
        return HasInputAuthority;
    }

    
    public override void Spawned()
    {
        // dừng phương thức nếu đây không phải xe của mình
        if (!LaiXeCuaMinh()) return;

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

    public override void FixedUpdateNetwork()
    {
        if (!HasStateAuthority) return;

        // lấy dữ liệu điều khiển của người chơi tương ứng
        if (GetInput<DuLieuDieuKhienXe>(out DuLieuDieuKhienXe duLieu))
        {
            // giới hạn giá trị ga nhận được
            duLieuNhan.ga = GioiHanGiaTri(duLieu.ga, 0f, 1f);

            // giới hạn giá trị phanh nhận được
            duLieuNhan.phanh = GioiHanGiaTri(duLieu.phanh, 0f, 1f);

            // giới hạn giá trị đánh lái nhận được
            duLieuNhan.danhLai = GioiHanGiaTri(duLieu.danhLai, -1f, 1f);
        }
        else
        {
            // đặt lại dữ liệu nếu không nhận được đầu vào
            duLieuNhan = default;
        }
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
