using UnityEngine;
using UnityEngine.InputSystem; // sử dụng hệ thống đầu vào mới của Unity

public class DieuKhienXe : MonoBehaviour
{
    private Rigidbody rb; // lưu rigibody để xử lý vật lý và tính tốc độ xe
    private float ga = 0f; // lưu mốc nhấn ga của người chơi từ 0 đến 1
    private float phanh = 0f; // lưu mốc nhấn phanh của người chơi từ 0 đến 1
    private bool tuDong = false; // trạng thái điều khiển xe tự động
    [SerializeField] private float danhLai = 0f; // lưu mốc đánh lái của người chơi từ -1 đến 1
    [SerializeField] private float tocDo = 0f; // lưu tốc độ hiện tại của xe theo km/h
    [SerializeField] private bool online = false; // xác định xe đang sử dụng chế độ điều khiển online
    

    public WheelCollider banhTruocTrai; // điều khiển bánh xe vật lý trước trái
    public WheelCollider banhTruocPhai; // điều khiển bánh xe vật lý trước phải
    public WheelCollider banhSauTrai; // điều khiển bánh xe vật lý sau trái
    public WheelCollider banhSauPhai; // điều khiển bánh xe vật lý sau phải
    public float lucDongCo = 1500f; // mo-men xoắn tối đa truyền đến mỗi bánh xe
    public float lucPhanh = 3000f; // mô-men phanh tối đa tại mỗi bánh xe
    public float gocDanhLaiToiDa = 30f; // gới hạn góc đánh lái tối đa của 2 bánh xe trước
    public float tocDoToiDa = 280f; // giới hạn tốc độ tối đa của xe theo km/h
    public float doOnDinh = 2f; // điều chỉnh cường độ hỗ trợ giảm trượt ngang của xe
    public float doNhayNghieng = 2f; // điều chỉnh độ nhạy khi nghiêng điện thoại để đánh lái
    public float vungChet = 0.05f; // bỏ qua tín hiệu đánh lái quá nhỏ khi nghiêng điện thoại
    public float tocDoMuot = 8f; // điều chỉnh tốc độ làm mượt tín hiệu đánh lái khi nghiêng điện thoại
    public NutDieuKhien nutGa; // tham chiếu đến Script điều khiển nút ga
    public NutDieuKhien nutPhanh; // tham chiếu đến Script điều khiển nút phanh

    // khởi tạo các tham chiếu cần thiết của xe
    private void Awake()
    {
        // lấy rigibody của xe người chơi
        rb = GetComponent<Rigidbody>();

        if (Accelerometer.current != null)
        {
            // kích hoạt cảm biến gia tốc nếu thiết bị hỗ trợ
            InputSystem.EnableDevice(Accelerometer.current);
        }
    }

    // cập nhật dữ liệu điều khiển trong mỗi khung hình
    private void Update()
    {
        // ngăn đọc điều khiển trực tiếp khi xe chạy tự động hoặc online
        if (tuDong || online)
        {
            return;
        }

        // sử dụng điều khiển bằng độ nghiêng trên điện thoại hoặc unity remote
        if (Application.isMobilePlatform || (Accelerometer.current != null && Accelerometer.current.remote))
        {
            // điều khiển hướng lái bằng độ nghiêng điện thoại
            DocDoNghieng();

            // đọc trạng thái ga và phanh từ 2 nút cảm úng mỗi khung hình
            DocCamUng();
        }
        else
        {
            // điều khiển xe bằng bàn phím trên máy tính
            DocBanPhim();
        }
    }

    // cập nhật các chức năng vật lý của xe
    void FixedUpdate()
    {
        // ngăn xử lý vật lý Offline khi xe đang ở chế độ Online
        if (online) return;

        // xử lý vật lý xe Offline
        XuLyVatLyXe();
    }

    // xử lý vật lý xe dùng chung cho Offline và Online
    public void XuLyVatLyXe()
    {
        
        // cập nhật tốc độ hiện tại của xe
        CapNhatTocDo();

        // xử lý lực truyền động
        TangToc();

        // xử lý lực phanh
        PhanhXe();

        // xử lý góc đánh lái
        DanhLai();

        // hỗ trợ ổn định và giảm trượt ngang
        OnDinhXe();
    }

    // xử lý chức năng tăng tốc của xe
    public void TangToc()
    {
        // tính mô-men xoắn thực tế dựa trên mức nhấn ga
        var moMen = ga * lucDongCo;

        // ngắt mô-men dẫn động khi người chơi nhấn phanh
        if (phanh > 0f)
            moMen = 0f;

        // ngắt mô-men dẫn động khi xe đạt tốc độ tối đa
        if (tocDo >= tocDoToiDa)
            moMen = 0f;

        // truyền mô-men xoắn cho bánh sau trái
        banhSauTrai.motorTorque = moMen;

        // truyền mô-men xoắn cho bánh sau phải
        banhSauPhai.motorTorque = moMen;

        

    }

    // xử lý chức năng giảm tốc và dừng xe
    public void PhanhXe()
    {
        // tính mô-men phanh trên mức nhấn phanh
        var moMenPhanh = phanh * lucPhanh;

        // truyền mô-men phanh cho bánh trước trái
        banhTruocTrai.brakeTorque = moMenPhanh;

        // truyền mô-men phanh cho bánh trước phải
        banhTruocPhai.brakeTorque = moMenPhanh;

        // truyền 60% mô-men phanh cho bánh sau trái
        banhSauTrai.brakeTorque = moMenPhanh * 0.6f;

        // truyền 60% mô-men phanh cho bánh sau phải
        banhSauPhai.brakeTorque = moMenPhanh * 0.6f;
    }

    // tính và cập nhật tốc độ hiện tại của xe theo km/h
    public void CapNhatTocDo()
    {
        // tính tốc độ hiện tại của xe theo km/h
        tocDo = rb.linearVelocity.magnitude * 3.6f; 
    }

    // xử lý góc đánh lái của xe theo tốc độ
    public void DanhLai()
    {
        // tính tỉ lệ tốc độ hiện tại trong khoảng từ 0 đến 1
        float tiLeTocDo = Mathf.Clamp01(tocDo / tocDoToiDa);

        // giảm góc lái tối đa khi tốc độ xe tăng
        float gocLai = Mathf.Lerp(gocDanhLaiToiDa, 5f, tiLeTocDo);

        // tính góc lái thực tế theo mức danh lái của người chơi
        float gocLaiThuc = danhLai * gocLai;

        // điều chỉnh góc lái của bánh trước trái
        banhTruocTrai.steerAngle = gocLaiThuc;

        // điều chỉnh góc lái của bánh trước phải
        banhTruocPhai.steerAngle = gocLaiThuc;
    }

    // hỗ trợ ổn định xe bằng cách hạn chế trượt ngang
    public void OnDinhXe()
    {
        // dừng hỗ trợ ổn định nếu có bánh xe không tiếp đất
        if (!banhTruocTrai.isGrounded || !banhTruocPhai.isGrounded ||
            !banhSauTrai.isGrounded || !banhSauPhai.isGrounded)
            return;

        // tính vận tốc trượt ngang so với thân xe
        float truotNgang = Vector3.Dot(rb.linearVelocity, transform.right);

        // tính gia tốc ngược hướng trượt ngang của xe
        Vector3 giaToc = -transform.right * truotNgang * doOnDinh;

        // áp dụng gia tốc chống trượt ngang lên xe
        rb.AddForce(giaToc, ForceMode.Acceleration); 
    }

    // đọc dữ liệu điều khiển xe từ bàn phím
    public void DocBanPhim()
    {
        // nhấn w để tăng tốc, thả w để ngắt ga
        ga = Keyboard.current != null && Keyboard.current.wKey.isPressed ? 1f : 0f;

        // nhấn s để phanh, thả s để ngắt phanh
        phanh = Keyboard.current != null && Keyboard.current.sKey.isPressed ? 1f : 0f;

        // nhấn a để đánh lái trái, nhấn d để đánh lái phải
        danhLai = Keyboard.current != null ? (Keyboard.current.dKey.isPressed ? 1f : 0f) -
                   (Keyboard.current.aKey.isPressed ? 1f : 0f) : 0f;
    }
    
    // đọc và xử lý dữ liệu nghiêng điện thoại để đánh lái
    public void DocDoNghieng()
    {
        // thoát hàm nếu thiết bị không có cảm biến gia tốc
        if (Accelerometer.current == null)
        {
            return;
        }

        // đọc dữ liệu gia tốc theo 3 trục x,y,z
        Vector3 giaToc = Accelerometer.current.acceleration.ReadValue();

        // lấy giá trị gia tốc theo trục ngang của điện thoại
        float nghieng = giaToc.x;

        // tính mức đánh lái dựa trên độ nghiêng và hệ số nhạy
        float mucLai = nghieng * doNhayNghieng;

        // giới hạn mức đánh lái trong phạm vi từ -1 đến 1
        mucLai = Mathf.Clamp(mucLai, -1, 1);

        // bỏ qua mức đánh lái quá nhỏ để hạn chế xe tự chuyển hướng
        if (Mathf.Abs(mucLai) <= vungChet)
        {
            mucLai = 0f;
        }

        // chuyển dần mức đánh lái hiện tại đến mức đánh lái mong muốn
        danhLai = Mathf.Lerp(danhLai, mucLai, tocDoMuot * Time.deltaTime);
    }

    // đọc trạng thái nút ga và nút phanh trên màn hình cảm ứng
    public void DocCamUng()
    {
        // nhấn ga thì nhận 1, ngược lại nhận 0
        ga = nutGa != null && nutGa.LayTrangThai() ? 1f : 0f;

        // nhấn giữ phanh thì nhận 1, ngược lại nhận 0
        phanh = nutPhanh != null && nutPhanh.LayTrangThai() ? 1f : 0f;
    }

    // chuyển đổi chế độ điều khiển xe
    public void DatTuDong(bool trangThai)
    {
        // cập nhật trạng thái điều khiển tự động
        tuDong = trangThai;

        // đặt lại mức ga khi chuyển chế độ điều khiển
        ga = 0f;

        // đặt lại mức phanh khi chuyển chế độ điều khiển
        phanh = 0f;

        // đặt lại mức đánh lái khi chuyển chế độ điều khiển
        danhLai = 0f;
    }

    // tiếp nhận mức ga và phanh tự động
    public void DatGaPhanh(float mucGa, float mucPhanh)
    {
        // chỉ tiếp nhận lệnh khi đang điều khiển tự động
        if (!tuDong)
        {
            return;
        }

        // tiếp nhận và giới hạn mức ga tự động
        ga = Mathf.Clamp01(mucGa);

        // tiếp nhận và giới hạn mức phanh tự động
        phanh = Mathf.Clamp01(mucPhanh);

        
    }

    public float LayTocDo()
    {
        // trả về tốc độ hiện tại của xe
        return tocDo;
    }

    // tiếp nhận dữ liệu điều khiển xe từ hệ thống Multiplayer
    public void DatDieuKhienOnline(float mucGa, float mucPhanh, float mucLai)
    {
        // chỉ tiếp nhận dữ liệu khi xe đang ở chế độ Online
        if (!online) return;

        // tiếp nhận và giới hạn mức ga Online từ 0 đến 1
        ga = Mathf.Clamp01(mucGa);

        // tiếp nhận và giới hạn mức phanh Online từ 0 đến 1
        phanh = Mathf.Clamp01(mucPhanh);

        // tiếp nhận và giới hạn mức đánh lái Online từ -1 đến 1
        danhLai = Mathf.Clamp(mucLai, -1f, 1f);
    }
}
