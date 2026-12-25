using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;
using TMPro;

public class GiaoDienVeDichOnline : MonoBehaviour
{
    [Header("Hệ thống Online")]
    [SerializeField] private QuanLyCuocDuaOnline cuocDuaOnline;

    [Header("Hiệu ứng Timeline")]
    [SerializeField] private PlayableDirector timelineVeDich;

    [Header("Giao diện")]
    [SerializeField] private CanvasGroup giaoDienDieuKhien;
    [SerializeField] private CanvasGroup giaoDienVeDich;
    [SerializeField] private GameObject nhomChoKetThuc;

    [Header("Thông tin về đich")]
    [SerializeField] private TextMeshProUGUI thuHang;
    [SerializeField] private TextMeshProUGUI thoiGianHoanThanh;

    [Header("Thời gian chờ")]
    [SerializeField] private TextMeshProUGUI thoiGianCho;
    [SerializeField] private Image thanhThoiGian;

    [Header("Màu sắc cảnh báo")]
    [SerializeField] private Color mauBinhThuong = new Color(255, 204, 0, 255);
    [SerializeField] private Color mauCanhBao = new Color(255, 69, 69, 255);

    // lưu thông tin xe của người choi hiện tại
    private QuanLyXeOnline xeOnline;

    // kiểm tra giao diện về đích đã được kích hoạt
    private bool daHienGiaoDien;

    // kiểm tra giao diện đã được ẩn khi kết thúc cuộc đua
    private bool daAnGiaoDien;

    private void Update()
    {
        // kiểm tra xe và hệ thống cuộc đua còn hợp lệ
        if (xeOnline == null || xeOnline.Object == null ||
            !xeOnline.Object.IsValid ||
            cuocDuaOnline == null || cuocDuaOnline.Object == null ||
            !cuocDuaOnline.Object.IsValid)
        {
            KhoiPhucGiaoDien();
            return;
        }

        // chỉ cập nhật giao diện của người chơi hiện tại
        if (!xeOnline.HasInputAuthority) return;

        // khôi phục giao diện khi xe chưa về đích
        if (!xeOnline.DaVeDich)
        {
            KhoiPhucGiaoDien();
            return;
        }

        // kiểm tra cuộc đua đã kết thúc
        if (cuocDuaOnline.TrangThai == QuanLyCuocDuaOnline.TrangThaiDua.KetThuc)
        {
            if (!daAnGiaoDien)
            {
                HienGiaoDienVeDich();
                AnGiaoDienVeDich();
                daAnGiaoDien = true;
            }

            return;
        }

        // kích hoạt giao diện khi xe về đích
        HienGiaoDienVeDich();

        // liên tục cập nhật thời gian chờ
        CapNhatThoiGianCho();
    }

    // nhận thông tin xe của người chơi hiện tại
    public void DatXeTheoDoi(QuanLyXeOnline xeMoi)
    {
        // lưu tham chiếu xe Online
        xeOnline = xeMoi;
    }

    // cập nhật thứ hạng của người chơi khi về đích
    private void CapNhatThuHang()
    {
        // kiểm tra xe và giao diện thứ hạng
        if (xeOnline == null || thuHang == null) return;

        // lấy thứ hạng đã được đồng bộ
        int hang = xeOnline.ThuHang;

        // bỏ qua thứ hạng chưa hợp lệ
        if (hang <= 0) return;

        // xác định hậu tố thứ hạng
        string hauTo = hang switch
        {
            1 => "ST",
            2 => "ND",
            3 => "RD",
            _ => "TH"
        };

        // hiện thị thứ hạng lên giao diện
        thuHang.text = hang.ToString() + hauTo;
    }

    // cập nhật thời gian hoàn thành cuộc đua
    private void CapNhatThoiGianHoanThanh()
    {
        // kiểm tra các đối tượng cần thiết
        if (xeOnline == null || cuocDuaOnline == null ||
            thoiGianHoanThanh == null) return;

        // lấy tổng số Tick từ lúc xuất phát đến khi về đích
        int tongTick = xeOnline.TickHoanThanh - cuocDuaOnline.TickXuatPhat;

        // bỏ qua thời gian chưa hợp lệ
        if (tongTick <= 0) return;

        // chuyển số Tick thành mili giây
        int tongMiliGiay = Mathf.RoundToInt(
            tongTick * xeOnline.Runner.DeltaTime * 1000f);

        // tính số phút 
        int phut = tongMiliGiay / 60000;

        // tính số giây còn lại
        int giay = (tongMiliGiay / 1000) % 60;

        // tính số mili giây còn lại
        int miliGiay = tongMiliGiay % 1000;

        // hiện thị thời gian hoàn thành
        thoiGianHoanThanh.text = $"{phut:00}:{giay:00}.{miliGiay:000}";
    }

    // cập nhật thời gian chờ người chơi khác về đích
    private void CapNhatThoiGianCho()
    {
        // kiểm tra các đối tượng cần thiết
        if (cuocDuaOnline == null || nhomChoKetThuc == null ||
            thoiGianCho == null || thanhThoiGian == null) return;

        // lấy thời gian còn lại từ bộ đếm của Photon Fusion
        float thoiGianConLai = cuocDuaOnline.BoDemKetThuc
            .RemainingTime(cuocDuaOnline.Runner) ?? 0f;

        // ẩn giao diện chờ khi hết thời gian
        if (thoiGianConLai <= 0f)
        {
            nhomChoKetThuc.SetActive(false);
            return;
        }

        // hiện thị giao diện chờ
        nhomChoKetThuc.SetActive(true);

        // làm tròn số giây lên
        int soGiay = Mathf.CeilToInt(thoiGianConLai);

        // hiện thị số giây còn lại
        thoiGianCho.text = soGiay + "s";

        // cập nhật tỷ lệ thanh thời gian
        thanhThoiGian.fillAmount = Mathf.Clamp01(thoiGianConLai / 30f);

        // xác định màu cảnh báo trong 10 giây cuối
        Color mauHienTai = thoiGianConLai <= 10f
            ? mauCanhBao : mauBinhThuong;

        // cập nhật màu chữ và thanh thời thanh
        thoiGianCho.color = mauHienTai;
        thanhThoiGian.color = mauHienTai;
    }

    // kích hoạt giao diện khi người chơi về đích
    private void HienGiaoDienVeDich()
    {
        // ngăn kích hoạt Timeline nhiều lần
        if (daHienGiaoDien) return;

        // kiểm tra các đối tượng cần thiết
        if (timelineVeDich == null || giaoDienDieuKhien == null ||
            giaoDienVeDich == null || xeOnline == null ||
            cuocDuaOnline == null) return;

        // đánh dấu đã kích hoạt giao diện
        daHienGiaoDien = true;

        // khóa tương tác với giao diện điều khiển
        giaoDienDieuKhien.interactable = false;
        giaoDienDieuKhien.blocksRaycasts = false;

        // cập nhật thông tin thành tích cá nhân
        CapNhatThuHang();
        CapNhatThoiGianHoanThanh();

        // cập nhật thời gian chờ hiện tại
        CapNhatThoiGianCho();

        // đưa Timeline về thời điểm bắt đầu
        timelineVeDich.time = 0;

        // áp dụng thông số tại Frame đầu tiên
        timelineVeDich.Evaluate();

        // phát Timeline giao diện về đích
        timelineVeDich.Play();
    }

    // khôi phục giao diện khi rời phòng hoặc đua lại
    private void KhoiPhucGiaoDien()
    {
        // bỏ qua nếu chưa kích hoạt giao diện về đích
        if (!daHienGiaoDien) return;

        // dừng Timeline và đưa về thời điểm bắt đầu
        if (timelineVeDich != null)
        {
            timelineVeDich.Stop();
            timelineVeDich.time = 0;
        }

        // khôi phục giao diên điều khiển
        if (giaoDienDieuKhien != null)
        {
            giaoDienDieuKhien.alpha = 1;
            giaoDienDieuKhien.interactable = true;
            giaoDienDieuKhien.blocksRaycasts = true;
        }

        // ẩn giao diện về đích
        if (giaoDienVeDich != null)
        {
            giaoDienVeDich.alpha = 0;
        }

        // ẩn nhóm chờ kết thúc
        if (nhomChoKetThuc != null)
        {
            nhomChoKetThuc.SetActive(false);
        }

        // cho phép kích hoạt lại trong cuộc đua tiếp theo
        daHienGiaoDien = false;

        // cho phép ẩn giao diện trong cuộc đua tiếp theo
        daAnGiaoDien = false;
    }

    // ẩn giao diện về đích khi cuộc đua kết thúc
    private void AnGiaoDienVeDich()
    {
        // bỏ qua nếu chưa kích hoạt giao diện
        if (!daHienGiaoDien) return;

        // đưa Timeline đến Frame cuối cùng
        if (timelineVeDich != null)
        {
            timelineVeDich.time = timelineVeDich.duration;
            timelineVeDich.Evaluate();
            timelineVeDich.Pause();
        }

        // ẩn giao diện về đích
        if (giaoDienVeDich != null)
        {
            giaoDienVeDich.alpha = 0f;
        }

        // ẩn nhóm chờ kết thúc
        if (nhomChoKetThuc != null)
        {
            nhomChoKetThuc.SetActive(false);
        }
    }
}
