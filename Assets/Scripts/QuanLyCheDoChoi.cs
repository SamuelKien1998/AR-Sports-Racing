using UnityEngine;
using TMPro; // sử dụng các chức năng của TextMeshPro
using System.Collections; // hỗ trợ IEnumerator để sử dụng Croutine

public class QuanLyCheDoChoi : MonoBehaviour
{
    
    public GameObject cameraXe; // tham chiếu đến Camera theo xe
    
    public GameObject giaoDien; // tham chiếu đến giao diện điều khiển xe
    public DieuKhienXe dieuKhien; // tham chiếu đến Script điều khiển xe
    public Rigidbody rbXe; // tham chiếu đến hệ thống vật lý của xe
    public QuanLyXuatPhat quanLyXuatPhat; // tham chiếu đến hệ thống xuất phát
    public TextMeshProUGUI demNguoc; // tham chiếu đến giao diện đếm ngược
    public float thoiGianChuanBi = 5f; // thời gian chuẩn bị trước khi chạy đội hình

    private bool daBatDau = false; // kiểm tra chế độ đua xe đã bắt đầu hay chưa?

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // khởi động cuộc đua khi Scene bắt đầu
        BatDauDua();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // xử lý bắt đầu đua khi nhận diện AR thành công
    public void BatDauDua()
    {
        // ngăn kích hoạt đua xe nhiều lần
        if (daBatDau)
        {
            return;
        }

        // kiểm tra tham chiếu xuất phát và đếm ngược
        if (quanLyXuatPhat == null || demNguoc == null)
        {
            return;
        }

        // đánh dấu chế độ đua xe đã bắt đầu
        daBatDau = true;

        // khởi động Croutine chuyển đổi chế độ chơi
        StartCoroutine(ChuyenCheDo());
    }

    // xử lý chuyển đổi chế độ chơi
    private IEnumerator ChuyenCheDo()
    {
        // chờ đến khung hình tiếp theo
        yield return null;

        

        // kích hoạt Camera theo xe
        cameraXe.SetActive(true);

        

        

        

        // khóa điều khiển trong thời gian chuẩn bị
        dieuKhien.DatTuDong(true);

        // hiện thị giao diện diều khiển xe
        giaoDien.SetActive(true);

        // lưu thời gian chuẩn bị còn lại
        var thoiGianConLai = thoiGianChuanBi;

        // hiện thị giao diện đếm ngược
        demNguoc.gameObject.SetActive(true);

        // lặp khi vẫn còn thời gian chuẩn bị
        while (thoiGianConLai > 0f)
        {
            // làm tròn lên số giây còn lại
            var soDem = Mathf.CeilToInt(thoiGianConLai);

            // hiện thị số giây chuẩn bị còn lại
            demNguoc.text = soDem.ToString();

            // giảm thời gian chuẩn bị còn lại
            thoiGianConLai -= Time.deltaTime;

            // chờ khung hình tiếp theo
            yield return null;
        }

        // ẩn giao diện khi đếm ngược kết thúc
        demNguoc.gameObject.SetActive(false);

        // khôi phục hệ thống vật lý của xe
        rbXe.isKinematic = false;

        // khôi phục chế độ phát hiện va chạm liên tục
        rbXe.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        // kích hoạt hệ thống điều khiển xe
        dieuKhien.enabled = true;

        // tự động kịch hoạt chạy đội hình
        quanLyXuatPhat.BatDauChayDoiHinh();
    }
}
