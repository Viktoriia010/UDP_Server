using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace UDP_Server;

internal class My_Server
{
    public static event Action<string>? OnLog;
    private readonly int _PORT = 5000;
    public async Task RunAsync()
    {
        using UdpClient sender = new UdpClient();
        sender.EnableBroadcast = true;
        IPEndPoint endPoint = new IPEndPoint(IPAddress.Broadcast, _PORT);
        ulong counter = 0;
        while (true)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(counter.ToString());
            sender.Send(bytes, bytes.Length, endPoint);
            OnLog?.Invoke($"Sent {counter++}");
            await Task.Delay(1000);
        }
    }
}
