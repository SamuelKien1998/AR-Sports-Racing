using UnityEngine;
using System.Collections.Generic; // hỗ trợ lưu số vòng đua bằng Dictionary

public class QuanLyVongDua : MonoBehaviour
{
    public int tongVong = 3; // tổng số vòng đua cần hoàn thành trong 1 chặng
    public QuanLyThoiGian quanLyThoiGian; // tham chiếu đến hệ thống quản lý thời gian đua
    public Rigidbody xeNguoiChoi; // tham chiếu đến xe của người chơi

    // lưu số vòng đã hoàn thành của từng xe
    private Dictionary<Rigidbody, int> soVong = new Dictionary<Rigidbody, int>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // tiếp nhận xe vừa hoàn thành vòng đua hợp lệ
    public void HoanThanhVong(Rigidbody xe)
    {
        // kiểm tra xe chưa có dữ liệu số vòng đua
        if (!soVong.ContainsKey(xe))
        {
            // khởi tạo số vòng ban đầu cho xe
            soVong.Add(xe, 0);

            
        }

        // không tăng số vòng khi xe đã hoàn thành cuộc đua
        if (soVong[xe] >= tongVong)
        {
            return;
        }

        // tăng số vòng đã hoàn thành của xe thêm 1
        soVong[xe]++;

        

        // kiểm tra xe người chơi và tham chiếu hệ thống thời gian
        if (xe == xeNguoiChoi && quanLyThoiGian != null)
        {

            // ghi nhận thời gian hoàn thành vòng đua của người chơi
            quanLyThoiGian.GhiNhanVong();

            

            // kiểm tra người chơi đã hoàn thành đủ số vòng
            if (soVong[xe] == tongVong)
            {
                // dừng tính thời gian khi người chơi hoàn thành cuộc đua
                quanLyThoiGian.DungTinhGio();

                
            }

        }

        // kiểm tra xe đã hoàn thành đủ số vòng đua
        if (soVong[xe] == tongVong)
        {
            // thông báo xe đã hoàn thành số vòng đua
            Debug.Log(xe.name + " đã hoàn thành cuộc đua");
        }
    }

    // lấy số vòng đã hoàn thành của xe
    public int LaySoVong(Rigidbody xe)
    {
        // trả về 0 nếu xe chưa có dữ liệu vòng đua
        if (!soVong.ContainsKey(xe))
        {
            return 0;
        }

        // trả về số vòng đã hoàn thành của xe
        return soVong[xe];
    }
}
