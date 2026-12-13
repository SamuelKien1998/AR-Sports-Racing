using UnityEngine;
using System.Collections.Generic; // cho phép dử dụng danh sách List

public class QuanLyThoiGian : MonoBehaviour
{
       private float tongThoiGian = 0f; // lưu tổng thời gian đua tính bằng giây
      private float thoiGianVong = 0f; // lưu thời gian của vòng đua hiện tại
     private float vongNhanhNhat = 0f; // lưu thời gian hoàn thành vòng đua nhanh nhất
      private bool dangTinhGio = false; // kiểm soát trạng thái tính thời gian đua

    // lưu thời gian hoàn thành từng vòng đua
      private List<float> dsThoiGian = new List<float>();
    

    // cập nhật hệ thống thời gian mỗi khung hình
    void Update()
    {
        // không cập nhật thời gian nếu chưa bật tính giờ
        if (!dangTinhGio)
        {
            return;
        }

        // cộng thời gian đã trôi qua vào tồng thời gian đua
        tongThoiGian += Time.deltaTime;

        // cộng thời gian đã trôi qua vào vòng đua hiện tại
        thoiGianVong += Time.deltaTime;
    }

    // bắt đầu tính thời gian đua
    public void BatDauTinhGio()
    {
        // ngăn bắt đầu lại khi đang tính thời gian
        if (dangTinhGio)
        {
            return;
        }

        // đặt lại tổng thời gian khi bắt đầu cuộc đua mới
        tongThoiGian = 0f;

        // đặt lại thời gian vòng hiện tại khi bắt đầu cuộc đua mới
        thoiGianVong = 0f;

        // đặt lại thành tích vòng nhanh nhất khi bắt đầu cuộc đua mới
        vongNhanhNhat = 0f;

        // xóa dữ liệu thời gian các vòng đua cũ
        dsThoiGian.Clear();

        // kích hoạt trạng thái tính thời gian đua
        dangTinhGio = true;
    }

    // ghi nhận thời gian hoàn thành vòng đua hợp lệ
    public void GhiNhanVong()
    {
        // không ghi nhận vòng đua nếu hệ thống không tính giờ
        if (!dangTinhGio)
        {
            return;
        }

        // lưu thời gian của vòng đua vừa hoàn thành
        dsThoiGian.Add(thoiGianVong);

        // kiểm tra điều kiện cập nhật vòng nhanh nhất
        if (vongNhanhNhat == 0f || thoiGianVong < vongNhanhNhat)
        {
            // cập nhật thành tích vòng đua nhanh nhất
            vongNhanhNhat = thoiGianVong;
        }

        // đặt lại thời gian để bắt đầu tính vòng tiếp theo
        thoiGianVong = 0f;
    }

    // dừng tính thời gian khi cuộc đua kết thúc
    public void DungTinhGio()
    {
        // dừng cập nhật thời gian đua
        dangTinhGio = false;
    }

    // truy xuất tổng thời gian đua
    public float LayTongThoiGian()
    {
        // trả về tổng thời gian đua hiện tại
        return tongThoiGian;
    }

    // truy xuất thời gian vòng đua hiện tại
    public float LayThoiGianVong()
    {
        // trả về thời gian vong đua hiện tại
        return thoiGianVong;
    }

    // truy xuất thời gian vòng đua nhanh nhất
    public float LayVongNhanhNhat()
    {
        // trả về thời gian vòng đua nhanh nhất
        return vongNhanhNhat;
    }

    // truy xuất thời gian của vòng đua được yêu cầu
    public float LayThoiGianTungVong(int soVong)
    {
        // ngăn truy xuất vòng đua không hợp lệ
        if (soVong <= 0f || soVong > dsThoiGian.Count)
        {
            return 0f;
        }

        // trả về thời gian của vòng đua được yêu cầu
        return dsThoiGian[soVong - 1];
    }

    // truy xuất trạng thái tính giờ của cuộc đua
    public bool LayTrangThaiTinhGio()
    {
        // trả về trạng thái tính giờ hiện tại
        return dangTinhGio;
    }
}
