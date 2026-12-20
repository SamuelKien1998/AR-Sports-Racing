using UnityEngine;
using Fusion;
using System.Collections.Generic;

public class QuanLyTaoXe : SimulationBehaviour, IPlayerJoined, IPlayerLeft
{
    [Header("Thiết lập xe Multiplayer")]
    public NetworkObject mauXe; // tham chiếu đến Prefab xe người chơi Online
    public Transform[] viTriTaoXe; // mảng chứa 6 vị trí xuất phát

    // lưu vị trí đã cấp cho từng người chơi
    private Dictionary<PlayerRef, int> viTriDaDung = new Dictionary<PlayerRef, int>();

    // lưu chiếc xe đã tạo cho từng người chơi
    private Dictionary<PlayerRef, NetworkObject> xeDaTao = new Dictionary<PlayerRef, NetworkObject>();

    public void PlayerJoined(PlayerRef player)
    {
        // chỉ cho phép Host tạo xe người chơi
        if (!Runner.IsServer) return;
        
        // nếu người chơi đã được cấp vị trí, không tiếp tục tạo xe
        if (viTriDaDung.ContainsKey(player)) return;

        // dừng phương thức và hiện thị lỗi nếu chưa gán Prefab xe
        if (mauXe == null)
        {
            Debug.LogError("Chưa gán Prefab xe người chơi");
            return;
        }

        // tìm chỉ số vị trí còn trống
        int chiSo = TimViTriTrong();

        // nếu không tìm được vị trí hợp lệ, hiện thị cảnh báo và dừng phương thức
        if (chiSo == -1)
        {
            Debug.LogError("Không còn vị trí tạo xe");
            return;
        }

        // lấy Transform của vị trí vừa tìm được để sử dụng Position và Rotation khi tạo xe
        Transform viTri = viTriTaoXe[chiSo];

        // tạo xe qua mạng tại vị trí xuất phát được chọn
        NetworkObject xe = Runner.Spawn(
            mauXe,
            viTri.position,
            viTri.rotation,
            player
         );

        // dừng phương thức nếu không thể tạo xe
        if (xe == null)
        {
            Debug.LogError("Không thể tạo xe người chơi");
            return;
        }

        // liên kết xe vừa tạo với người chơi tương ứng
        Runner.SetPlayerObject(player, xe);

        // lưu vị trí xuất phát đã cấp cho người chơi
        viTriDaDung.Add(player, chiSo);

        // lưu tham chiếu đến xe của người chơi
        xeDaTao.Add(player, xe);

    }

    public void PlayerLeft(PlayerRef player)
    {
        // chỉ cho phép Host xử lý việc xóa xe
        if (!Runner.IsServer) return;

        // tìm chiếc xe của người chơi vừa rời phòng
        if (xeDaTao.TryGetValue(player, out NetworkObject xe))
        {
            // kiểm tra xe còn tồn tại và hợp lệ trên mạng
            if (xe != null && xe.IsValid)
            {
                // xóa xe người chơi khỏi phiên chơi Multiplayer
                Runner.Despawn(xe);
            }
        }

        // xóa tham chiếu đến xe của người chơi đã rời phòng
        xeDaTao.Remove(player);

        // giải phóng vị trí xuất phát của người chơi
        viTriDaDung.Remove(player);
    }

    public int TimViTriTrong()
    {
        // nếu mảng chưa được thiết lập, trả về -1, nghĩa là không tìm được vị trí hợp lệ
        if (viTriTaoXe == null) return -1;

        // lần lượt kiểm tra các vị trí có trong mảng, bắt đầu từ chỉ số 0
        for (int i = 0; i < viTriTaoXe.Length; i++)
        {
            if (viTriTaoXe[i] != null && !viTriDaDung.ContainsValue(i))
                return i;
        }

        // trả về chỉ số vị trí còn trống đầu tiên và kết thúc phương thức
        return -1;
    }
}
