using UnityEngine;
using UnityEngine.Playables;

public class CameraTheoXe : MonoBehaviour
{
    public Transform xe; // tham chiếu đến Transform của xe người chơi để Camera bám theo

    [Header("Camera về đích Online")]
    [SerializeField] private Transform tamCameraVeDich;
    [SerializeField] private Transform diemDatCamera;
    [SerializeField] private PlayableDirector timelineVeDich;

    // lưu thông tin xe Online đang theo dõi
    private QuanLyXeOnline xeOnline;

    // kiểm tra Camera đã chuyển sang chế độ về đích
    private bool dangQuayVeDich;

    public float khoangCach = 7f; // khoảng cách Camera duy trì phía sau xe người chơi
    public float doCao = 3.5f; // độ cao Camera so với gốc tọa độ xe người chơi
    public float tocDoBam = 8f; // điều chỉnh mức độ phản hồi khi Camera bám theo vị trí xe
    public float tocDoXoay = 5f; // điều chỉnh mức độ phản hồi khi Camera xoay theo hướng xe
    public float nhinTruoc = 6f;  // khoảng cách từ gốc tọa độ xe đến điểm nhìn phía trước
    public LayerMask lopVatCan; // lọc các lớp vật thể mà Camera cần tránh
    public float banKinhQuet = 0.3f; // bán kính hình cầu dùng để quét vật cản Camera
    public float khoangAnToan = 0.1f; // khoảng cách lùi thêm để Camera không nằm quá sát vật cản

    // tốc độ làm mượt hướng di chuyển của xe
    public float tocDoOnDinhHuong = 12f;

    // lưu hướng xe đã được làm mượt
    private Vector3 huongXeMuon;

    // lưu xe đang được Camera theo dõi
    private Transform xeTruoc;

    // bắt đầu hiệu ứng Camera khi xe về đích
    private void BatDauCameraVeDich()
    {
        // ngăn kích hoạt Timeline nhiều lần
        if (dangQuayVeDich) return;

        // kiểm tra các đối tượng cần thiết
        if (tamCameraVeDich == null || diemDatCamera == null ||
            timelineVeDich == null || xe == null) return;

        // đánh dấu đang quay Camera về đích
        dangQuayVeDich = true;

        // đặt tâm Camera tại vị trí xe
        tamCameraVeDich.position = xe.position;

        // lấy hướng xoay ngang của xe
        tamCameraVeDich.rotation = Quaternion.Euler(0f, xe.eulerAngles.y, 0f);

        // đưa Timeline về thời điểm bắt đầu
        timelineVeDich.time = 0;

        // cập nhật trạng thái tại Frame đầu tiên
        timelineVeDich.Evaluate();

        // phát hiệu ứng Camera về đích
        timelineVeDich.Play();
    }

    // cập nhật Camera trong quá trình quay về đích
    private void CapNhatCameraVeDich()
    {
        // kiểm tra các đối tượng cần thiết
        if (xe == null || tamCameraVeDich == null ||
            diemDatCamera == null) return;

        // cập nhật tâm Camera theo vị trí xe
        tamCameraVeDich.position = xe.position;

        // cập nhật hướng xoay ngang theo xe
        tamCameraVeDich.rotation = Quaternion.Euler(0f, xe.eulerAngles.y, 0f);

        // đặt Camera tại vị trí được Timeline điều khiển
        transform.position = diemDatCamera.position;

        // xác định điểm nhìn cao hơn vị trí gốc của xe 1 mét
        Vector3 diemNhin = xe.position + Vector3.up * 1f;

        // hướng Camera về phía xe
        transform.LookAt(diemNhin);
    }

    // kết thúc chế độ Camera về đích
    private void DungCameraVeDich()
    {
        // bỏ qua nếu Camera chưa chuyển sang chế độ về đích
        if (!dangQuayVeDich) return;

        // dừng Timeline nếu còn tồn tại
        if (timelineVeDich != null)
        {
            timelineVeDich.Stop();
            timelineVeDich.time = 0;
        }

        // khôi phục chế độ Camera thông thướng
        dangQuayVeDich = false;
    }

    // cập nhật Camera sau giai đoạn update của mỗi khung hình
    private void LateUpdate()
    {
        // dừng hiệu ứng khi không còn xe để theo dõi
        if (xe == null)
        {
            DungCameraVeDich();
            return;
        }

        // kiểm tra xe Online của người chơi hiện tại đã về đích
        if (xeOnline != null &&
            xeOnline.Object != null &&
             xeOnline.Object.IsValid &&
             xeOnline.HasInputAuthority &&
             xeOnline.DaVeDich)
        {
            // bắt đầu Timeline 1 lần
            BatDauCameraVeDich();

            // cập nhật Camera điện ảnh
            if (dangQuayVeDich)
            {
                CapNhatCameraVeDich();
                return;
            }
        }
        else
        {
            // khôi phục Camera khi bắt đầu cuộc đua mới
            DungCameraVeDich();
        }

        // khởi tạo hướng khi Camera nhận xe mới
        if (xeTruoc != xe)
        {
            xeTruoc = xe;
            huongXeMuon = xe.forward;
        }

        // tính hệ số làm mượt hướng xe
        float heSoHuong = 1f - Mathf.Exp(
            -tocDoOnDinhHuong * Time.deltaTime);

        // làm mượt sự thay đổi hướng xe
        huongXeMuon = Vector3.Slerp(
            huongXeMuon,
            xe.forward,
            heSoHuong
         );

        // sử dụng hướng đã được làm mượt
        Vector3 huongXe = huongXeMuon.normalized;
        
        // tính vị trí mục tiêu nằm phía sau xe
        Vector3 viTriCamera = xe.position - huongXe * khoangCach;

        // nâng vị trí mục tiêu của Camera lên theo trục y thế giới
        viTriCamera += Vector3.up * doCao;

        // xác định điểm bắt đầu quét vật cản phía trên vị trí gốc của xe
        Vector3 diemQuet = xe.position + Vector3.up * 1f;

        // tính Vector hướng quét từ xe đến vị trí mục tiêu của Camera
        Vector3 huongQuet = viTriCamera - diemQuet;

        // tính độ dài tối đa của quãng đường quét vật cản
        var doDaiQuet = huongQuet.magnitude;

        // chuẩn hóa Vector huongQuet về độ dài 1 và giữ nguyên hướng
        huongQuet = huongQuet.normalized;

        // quét hình cầu từ xe đến vị trí mục tiêu của Camera để phát hiện vật cản
        if (Physics.SphereCast(diemQuet, banKinhQuet, huongQuet,
            out RaycastHit vaCham, doDaiQuet, lopVatCan,
            QueryTriggerInteraction.Ignore))
        {
            // tính khoảng cách an toàn và ngăn kết quả bị âm
            var khoangCachAnToan = Mathf.Max(0f, vaCham.distance - khoangAnToan);

            // điều chỉnh vị trí mục tiêu của Camera để tránh vật cản
            viTriCamera = diemQuet + huongQuet * khoangCachAnToan;

            // đưa Camera đến vị trí an toàn khi phát hiện vật cản
            transform.position = viTriCamera;
        }
        else // khôi phục vị trí Camera mượt mà khi không còn vật cản
        {
            // nội suy vị trí Camera theo tốc độ phản hồi
            float heSoBam = 1f - Mathf.Exp(-tocDoBam * Time.deltaTime);

            // làm mượt chuyển động Camera
            transform.position = Vector3.Lerp(transform.position, viTriCamera, heSoBam);
        }

        // nội suy vị trí giúp Camera bám theo xe mượt mà
        transform.position = Vector3.Lerp(transform.position, viTriCamera, tocDoBam * Time.deltaTime);

        // xác định điểm nhìn nằm phía trước xe
        Vector3 diemNhin = xe.position + huongXe * nhinTruoc;

        // tính Vector hướng từ Camera đến điểm nhìn phía trước xe
        Vector3 huongNhin = diemNhin - transform.position;

        // tính góc xoay mục tiêu của Camera dựa trên hướng nhìn
        Quaternion gocXoay = Quaternion.LookRotation(huongNhin);

        // tính hệ số xoay ổn định theo thời gian
        float heSoXoay = 1f - Mathf.Exp(
            -tocDoXoay * Time.deltaTime);

        // làm mượt góc xoay Camera
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            gocXoay,
            heSoXoay
        );
    }

    // thay đổi chiếc xe mà Camera đang theo dõi
    public void DatXeTheoDoi(Transform xeMoi)
    {
        xe = xeMoi;

        // lấy thông tin xe Online đang được Camera theo dõi
        xeOnline = xeMoi != null ? xeMoi.GetComponent<QuanLyXeOnline>() : null;
    }
}
