using System;
using System.Collections;
using System.Net;
using System.Net.Sockets;
using System.Text;
using UnityEngine;

// Đảm bảo cấu trúc này khớp với JSON (key "landmarks" chứa mảng các Landmark)
[Serializable]
public class Landmark
{
    public float x;
    public float y;
    public float z;
}

[Serializable]
public class PoseData
{
    public Landmark[] landmarks;
}

public class PoseReceiver : MonoBehaviour
{
    // ... (Các Header và biến khác giữ nguyên)
    public Transform[] joints; // 33 joints
    public float smoothSpeed = 10f;

    private PoseData currentPose;
    private UdpClient udpClient;
    private const int listenPort = 5053; // Đặt port cố định

    void Start()
    {
        if (joints.Length == 0)
            Debug.LogWarning("⚠️ Bạn chưa gán các joint trong Inspector!");

        try
        {
            udpClient = new UdpClient(listenPort);
            // Dùng Threading thay vì Coroutine/yield return null trong hàm ReceiveData để tăng hiệu suất nhận.
            // (Tuy nhiên, code Coroutine của bạn vẫn hoạt động, chỉ là ít hiệu quả hơn cho IO block)
            StartCoroutine(ReceiveData());
            Debug.Log($"UDP Listener started on port {listenPort}");
        }
        catch (Exception e)
        {
            Debug.LogError($"❌ Không thể khởi tạo UDP Client: {e.Message}");
        }
    }

    void OnDestroy()
    {
        // Đóng client khi script bị hủy
        udpClient?.Close();
    }

    // Coroutine nhận UDP data
    private IEnumerator ReceiveData()
    {
        IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Any, 0);

        while (true)
        {
            // Sử dụng check Available để tránh blocking quá lâu (lợi ích khi dùng Coroutine)
            if (udpClient.Available > 0)
            {
                try
                {
                    byte[] data = udpClient.Receive(ref remoteEndPoint);
                    string json = Encoding.UTF8.GetString(data);
                    UpdatePoseFromJson(json);
                }
                catch (Exception e)
                {
                    // Lỗi Timeout hoặc Network
                    Debug.LogWarning("UDP receive warning: " + e.Message);
                }
            }
            yield return null; // Quan trọng: Nhường quyền điều khiển sau mỗi vòng lặp
        }
    }

    public void UpdatePoseFromJson(string json)
    {
        try
        {
            // Dùng JsonUtility yêu cầu Python gửi JSON dưới dạng { "landmarks": [...] }
            PoseData newPose = JsonUtility.FromJson<PoseData>(json);
            if (newPose != null && newPose.landmarks != null && newPose.landmarks.Length > 0)
            {
                currentPose = newPose;
                // Debug.Log("✅ Nhận pose data thành công: " + currentPose.landmarks.Length + " landmarks");
            }
        }
        catch (Exception e)
        {
            Debug.LogError("❌ Parse JSON lỗi: " + e.Message + "\nJSON: " + json);
        }
    }

    void Update()
    {
        if (currentPose == null || currentPose.landmarks == null || joints.Length == 0)
            return;

        int count = Mathf.Min(joints.Length, currentPose.landmarks.Length);

        // Điều chỉnh giá trị scale để khớp với không gian Unity của bạn
        const float ScaleFactor = 8f;

        for (int i = 0; i < count; i++)
        {
            Landmark lm = currentPose.landmarks[i];

            // MediaPipe: X (ngang: 0-1), Y (dọc: 0-1, 0 là trên cùng), Z (độ sâu)
            // Unity: X (ngang), Y (dọc: + là lên), Z (độ sâu: + là ra ngoài màn hình)

            Vector3 targetPos = new Vector3(
                lm.x * ScaleFactor - ScaleFactor / 2, // Chuẩn hóa X (0.5 là trung tâm)
                (1f - lm.y) * ScaleFactor,         // Đảo ngược Y (1-y) và Scale
                -lm.z * ScaleFactor                // Đảo ngược Z để khớp với không gian 3D
            );

            // Cập nhật vị trí khớp (nội suy mượt)
            joints[i].localPosition = Vector3.Lerp(
                joints[i].localPosition,
                targetPos,
                Time.deltaTime * smoothSpeed
            );
        }
    }
}