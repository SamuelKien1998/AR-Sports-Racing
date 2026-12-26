using Fusion;

// lưu dữ liệu kết quả của 1 người chơi
public struct DuLieuKetQuaOnline
{
    // mã định danh người chơi trong phòng
    public PlayerRef nguoiChoi;

    // tên hiện thị của người chơi
    public string tenNguoiChoi;

    // thứ hạng cuối cùng
    public int thuHang;

    // thời gian hoàn thành tính bằng mili giây
    public int thoiGianHoanThanh;

    // trạng thái không hoàn thành cuộc đua
    public bool khongHoanThanh;
}
