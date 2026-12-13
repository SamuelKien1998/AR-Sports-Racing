using UnityEngine;

public class HieuUngNut : MonoBehaviour
{
    public RectTransform hinhNut; // tham chiếu phần hình ảnh của nút điều khiển
    public float tyLeNhan = 0.8f; // tỷ lệ thu nhỏ hình ảnh khi nhấn nút

    private Vector3 tyLeGoc; // lưu tỷ lệ ban đầu của hình ảnh nút

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // kiểm tra tham chiếu hình ảnh hợp lệ
        if (hinhNut == null) return;

        // lưu tỷ lệ ban đầu của hình ảnh nút
        tyLeGoc = hinhNut.localScale;
    }

    public void _NhanNut()
    {
        // kiểm tra tham chiếu hình ảnh hợp lệ
        if (hinhNut == null) return;

        // thu nhỏ hình ảnh khi nhấn nút
        hinhNut.localScale = tyLeGoc * tyLeNhan;
    }

    public void _ThaNut()
    {
        // kiểm tra tham chiếu hình ảnh hợp lệ
        if (hinhNut == null) return;

        // khôi phục tỷ lệ ban đầu của hình ảnh nút
        hinhNut.localScale = tyLeGoc;
    }
}
