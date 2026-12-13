using UnityEngine;

public class DongBoBanhXe : MonoBehaviour
{
    public WheelCollider colliderBanhXe; // tiếng anh: wheel collider
    public Transform banhXe; // 
    public Transform nhomQuay;

    private Quaternion buGocBanh; // lưu góc xoay bù của cụm bánh xe
    private Quaternion buGocQuay; // lưu góc xoay bù của nhóm quay

    // lưu góc xoay ban đầu của bánh xe 
    void Start()
    {
        // lưu góc xoay bù của cụm bánh xe
        buGocBanh = Quaternion.Inverse(colliderBanhXe.transform.rotation) * banhXe.rotation;

        // lưu góc xoay bù của nhóm quay
        buGocQuay = Quaternion.Inverse(colliderBanhXe.transform.rotation) * nhomQuay.rotation;
    } 

    // cập nhật hính ảnh bánh xe theo trạng thái vật lý hiện tãi
    private void LateUpdate()
    {
        colliderBanhXe.GetWorldPose(out Vector3 viTri, out Quaternion gocQuay);

        // gán vị trí của bánh xe vật lý cho nhóm bánh xe 3D
        banhXe.position = viTri;

        // đồng bộ góc đánh lái và giữ đúng hướng gốc của bánh xe
        banhXe.rotation = colliderBanhXe.transform.rotation * Quaternion.Euler(0f, colliderBanhXe.steerAngle, 0f) * buGocBanh;

        // đồng bộ chuyển động quay và giữ đúng hướng gốc của nhóm quay
        nhomQuay.rotation = gocQuay * buGocQuay;
    }

    

    // Update is called once per frame
    void Update()
    {
        
    }
}
