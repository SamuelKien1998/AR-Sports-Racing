using UnityEngine;
using UnityEngine.InputSystem;

public class ThuThapDieuKhienXe : MonoBehaviour
{
    // lưu dữ liệu điều khiển hiện tại của người chơi
    private DuLieuDieuKhienXe duLieu;

    private void Update()
    {
#if UNITY_STANDALONE || UNITY_EDITOR

        // thu thập dữ liệu bàn phím mỗi khung hình trên máy tính
        DocBanPhim();

#endif
    }

    public void DatGa(float giaTri)
    {
        // giới hạn giá trị ga trong khoảng từ 0 đến 1
        duLieu.ga = Mathf.Clamp01(giaTri);
    }

    public void DatPhanh(float giaTri)
    {
        // giới hạn giá trị phanh trong khoảng từ 0 đến 1
        duLieu.phanh = Mathf.Clamp01(giaTri);
    }

    public void DatDanhLai(float giaTri)
    {
        // giới hạn giá trị đánh lái trong khoảng từ -1 đến 1
        duLieu.danhLai = Mathf.Clamp(giaTri, -1f, 1f);
    }

    // trả về toàn bộ dữ liệu điều khiển hiện tại
    public DuLieuDieuKhienXe LayDuLieu()
    {
        return duLieu;
    }

    public void DatLaiDuLieu()
    {
        // đưa toàn bộ dữ liệu điều khiển về giá trị mặc định
        duLieu = default;
    }

    public void DocBanPhim()
    {
        // lấy bàn phím hiện tại
        Keyboard banPhim = Keyboard.current;

        // đặt lại dữ liệu nếu không có bàn phím hoặc mất quyền tập trung
        if (banPhim == null || !Application.isFocused)
        {
            DatLaiDuLieu();
            return;
        }

        // đọc trạng thái phím W để điều khiển ga
        DatGa(banPhim.wKey.isPressed ? 1f : 0f);

        // đọc trạng thái phím S để điều khiển phanh
        DatPhanh(banPhim.sKey.isPressed ? 1f : 0f);

        // đọc giá trị đánh lái sang trái và phải
        float trai = banPhim.aKey.isPressed ? 1f : 0f;
        float phai = banPhim.dKey.isPressed ? 1f : 0f;

        // tính giá trị đánh lái và lưu dữ liệu
        DatDanhLai(phai - trai);
    }
}
