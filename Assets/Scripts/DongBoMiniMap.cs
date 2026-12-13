using UnityEngine;

public class DongBoMiniMap : MonoBehaviour
{
    public Transform xe; // tham chiếu xe cần đồng bộ trên mimi map
    public float doCao = 2f; // độ cao cố định của biểu tượng trên mini map

    

    // Update is called once per frame
    void LateUpdate()
    {
        // kiểm tra tham chiếu xe và đối tượng cha
        if (xe == null || transform.parent == null) return;

        // quy đổi vị trí xe về hệ tọa độ cục bộ của bản đồ
        Vector3 viTriXe = transform.parent.InverseTransformPoint(xe.position);

        // tính vị trí mới của biểu tượng
        Vector3 viTriMoi = new Vector3(viTriXe.x, doCao, viTriXe.z);

        // cập nhật vị trí biểu tượng trên mini map
        transform.localPosition = viTriMoi;
    }
}
