using UnityEngine;
using System;

public class PoseApplier2D : MonoBehaviour
{
    [Header("Input")]
    public UDPReceive udpReceiver;

    [Header("Bones (2D)")]
    public Transform leftUpperArm;
    public Transform leftForearm;
    public Transform rightUpperArm;
    public Transform rightForearm;

    [Header("Options")]
    public float lerpSpeed = 10f;
    public bool mirrorX = true; // webcam mirror

    void Update()
    {
        if (udpReceiver == null) return;
        string receivedData = udpReceiver.data;
        if (string.IsNullOrEmpty(receivedData)) return;

        string[] parts = receivedData.Split(',');
        if (parts.Length < 99) return; // 33 keypoints * 3

        Vector3[] kp = new Vector3[33];
        for (int i = 0; i < 33; i++)
        {
            int baseIdx = i * 3;
            float x = ParseFloatSafe(parts[baseIdx]);
            float y = ParseFloatSafe(parts[baseIdx + 1]);
            float z = ParseFloatSafe(parts[baseIdx + 2]);
            if (mirrorX) x = -x;
            kp[i] = new Vector3(x, -y, 0); // chỉ dùng X, Y
        }

        // Chỉ lấy các điểm cần thiết
        Vector2 Lshoulder = new Vector2(kp[11].x, kp[11].y);
        Vector2 Lelbow = new Vector2(kp[13].x, kp[13].y);
        Vector2 Lwrist = new Vector2(kp[15].x, kp[15].y);

        Vector2 Rshoulder = new Vector2(kp[12].x, kp[12].y);
        Vector2 Relbow = new Vector2(kp[14].x, kp[14].y);
        Vector2 Rwrist = new Vector2(kp[16].x, kp[16].y);

        // Tính góc giữa các vector để xoay trong mặt phẳng 2D
        ApplyArm2D(leftUpperArm, Lshoulder, Lelbow);
        ApplyArm2D(leftForearm, Lelbow, Lwrist);
        ApplyArm2D(rightUpperArm, Rshoulder, Relbow);
        ApplyArm2D(rightForearm, Relbow, Rwrist);
    }

    void ApplyArm2D(Transform bone, Vector2 from, Vector2 to)
    {
        if (bone == null) return;
        Vector2 dir = (to - from).normalized;
        if (dir.sqrMagnitude < 0.0001f) return;

        // Tính góc theo mặt phẳng XY (Z rotation)
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;

        // Giới hạn chỉ xoay quanh trục Z (2D)
        Quaternion targetRot = Quaternion.Euler(0, 0, angle);
        bone.rotation = Quaternion.Lerp(bone.rotation, targetRot, Time.deltaTime * lerpSpeed);
    }

    float ParseFloatSafe(string s)
    {
        float v = 0f;
        float.TryParse(s, System.Globalization.NumberStyles.Float,
            System.Globalization.CultureInfo.InvariantCulture, out v);
        return v;
    }
}
