using UnityEngine;

public class QuanLyXuatPhat : MonoBehaviour
{
    public float tocDoXuatPhat = 60f; // tốc độ chạy đội hình trước khi xuất phát (km/h)
   
    public Rigidbody rbXe; // tham chiếu đến thành phần vật lý của xe
    public DieuKhienXe dieuKhien; // tham chiếu đến hệ thống điều khiển xe
    public QuanLyThoiGian quanLyThoiGian; // tham chiếu đến hệ thống tính giờ cuộc đua
    public Transform vachXuatPhat; // tham chiếu vị trí và hướng vạch xuất phát

    private bool dangChayDoiHinh = false; // trạng thái xe đang tự chạy đội hình
    
    private bool daBatDauDua = false; // lưu trạng thái cuộc đua đã bắt đầu

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // cập nhật chuyển động vật lý khi chạy đội hình
    private void FixedUpdate()
    {
        // không xử lý chuyển động nếu chưa chạy đội hình
         if (!dangChayDoiHinh)
        {
            return;
        }

         // dừng xử lý nếu chưa có tham chiếu Rigibody
         if (rbXe == null)
        {
            return;
        }

         // kiểm tra tham chiếu hệ thống điều khiển xe
         if (dieuKhien == null)
        {
            return;
        }

         // kiểm tra tham chiếu vạch xuất phát
         if (vachXuatPhat == null)
        {
            return;
        }


         // chuyển tốc độ mục tiêu từ km/h sang m/s
        var tocDoMucTieu = tocDoXuatPhat / 3.6f;

        // lấy vận tốc theo hướng tiến của xe
        var tocDoHienTại = Vector3.Dot(rbXe.linearVelocity, rbXe.transform.forward);

        // tính độ chênh lệch tốc độ
        var chenhLech = tocDoMucTieu - tocDoHienTại;

        // tính mức ga dựa trên độ chênh lệch tốc độ
        var mucGa = Mathf.Clamp01(chenhLech / 5f);

        // tính mức ga tự động
        var mucPhanh = Mathf.Clamp01(-chenhLech / 5f);

        // truyền mức ga và phanh tự động đến xe
        dieuKhien.DatGaPhanh(mucGa, mucPhanh);

        // Vector từ vạch xuất phát đến xe
        Vector3 huongXe = rbXe.position - vachXuatPhat.position;

        // tính khoảng cách có dấu theo hướng xuất phát
        var khoangCach = Vector3.Dot(huongXe, vachXuatPhat.forward);
        
        // kiểm tra xe đã đến hoặc vượt qua vạch xuất phát
        var daQuaVach = khoangCach >= 0f;

        // tính vận tốc theo hướng xuất phát
        var huongChay = Vector3.Dot(rbXe.linearVelocity, vachXuatPhat.forward);

        // kiểm tra xe di chuyển đúng hướng xuất phát
        var dungHuong = huongChay > 0f;

        // kiểm tra đã đủ thời gian chạy đội hình
        if (daQuaVach && dungHuong)
        {
            // kết thúc chạy đội hình khi đủ thời gian
            KetThucChayDoiHinh();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // kích hoạt cơ chế tự chạy đội hình
    public void BatDauChayDoiHinh()
    {

        // ngăn kích hoạt trùng khi đang chạy đội hình
        if (dangChayDoiHinh)
        {
            return;
        }

        // ngăn chạy đội hình khi cuộc đua đã bắt đầu
        if (daBatDauDua)
        {
            return;
        }

        // kiểm tra tham chiếu trước khi kích hoạt
        if (rbXe == null || dieuKhien == null || quanLyThoiGian == null || vachXuatPhat == null)
        {
            return;
        }

        // kích hoạt chế độ điều khiển xe tự động
        dieuKhien.DatTuDong(true);

        

        // kích hoạt trạng thái tự chạy đội hình
        dangChayDoiHinh = true;
    }

    // xử lý kết thúc giai đoạn chạy đội hình
   public void KetThucChayDoiHinh()
    {

        // kết thúc trạng thái chạy đội hình
        dangChayDoiHinh = false;

        // xác nhận cuộc đua đã chính thức bắt đầu
        daBatDauDua = true;

        // trả quyền điều khiển xe cho người chơi
        dieuKhien.DatTuDong(false);

        // bắt đầu tính thời gian cuộc đua
        quanLyThoiGian.BatDauTinhGio();
    }

    // cung cấp trạng thái cuộc đua
    public bool LayTrangThaiDua()
    {
        // trả về trạng thái cuộc đua
        return daBatDauDua;
    }

    // cung cấp trạng thái chạy đội hình của cuộc đua
    public bool LayTrangThaiChayDoiHinh()
    {
        return dangChayDoiHinh;
    }
}
