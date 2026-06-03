using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;

public class SendMessageToServer : MonoBehaviour
{
    private TcpClient client;
    private NetworkStream stream;
    private Thread clientThread;

    public string serverIp = "127.0.0.1"; // 主机的IP地址
    public int serverPort = 5000;         // 主机的端口号
    public Text zt;                       // 用于显示状态的文本组件

    void Start()
    {
        clientThread = new Thread(ConnectToServer);
        clientThread.IsBackground = true;
        clientThread.Start();
    }

    void ConnectToServer()
    {
        try
        {
            client = new TcpClient();
            client.Connect(serverIp, serverPort);
            stream = client.GetStream();
            Debug.Log("连接成功");
            zt.text = "连接成功";
        }
        catch (SocketException e)
        {
            Debug.Log("SocketException: " + e);
            zt.text = "连接失败";
        }
    }

    // 发送信息的方法，可以绑定到按钮的点击事件
    public void SendMessageToServer1(string message)
    {
        if (client != null && client.Connected)
        {
            byte[] data = Encoding.ASCII.GetBytes(message);
            stream.Write(data, 0, data.Length);
            Debug.Log("已发送信息: " + message);
        }
        else
        {
            Debug.Log("未连接到服务器");
        }
    }

    void OnApplicationQuit()
    {
        if (clientThread != null && clientThread.IsAlive)
        {
            clientThread.Abort();
        }
        if (client != null)
        {
            client.Close();
        }
    }
}