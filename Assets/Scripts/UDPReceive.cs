using UnityEngine;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

public class UDPReceive : MonoBehaviour
{
    public string data = "";  // Dữ liệu pose nhận được
    private UdpClient client;
    private Thread receiveThread;
    private bool startReceiving = true;
    private int port = 5054;

    void Start()
    {
        client = new UdpClient(port);
        receiveThread = new Thread(ReceiveData);
        receiveThread.IsBackground = true;  // Tự động stop khi app quit
        receiveThread.Start();
        Debug.Log("UDP Receiver started on port " + port);
    }

    void ReceiveData()
    {
        while (startReceiving)
        {
            try
            {
                IPEndPoint anyIP = new IPEndPoint(IPAddress.Any, 0);
                byte[] dataByte = client.Receive(ref anyIP);
                data = Encoding.UTF8.GetString(dataByte);
                //Debug.Log("Received UDP data length: " + data.Length);
            }
            catch (System.Exception e)
            {
                if (startReceiving)  // Chỉ log nếu chưa quit
                {
                    Debug.LogError("UDP Error: " + e.Message);
                }
            }
        }
    }

    void OnApplicationQuit()
    {
        startReceiving = false;  // Dừng loop gracefully
        client?.Close();  // Đóng socket
        // Bỏ Abort() để tránh lỗi
        Debug.Log("UDP Receiver stopped");
    }

    void OnDestroy()
    {
        OnApplicationQuit();  // Gọi khi destroy object
    }
}