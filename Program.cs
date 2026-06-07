using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Server
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TcpListener server = new TcpListener(IPAddress.Any, 5000);

            server.Start();
            Console.WriteLine("Server started...");

            TcpClient client = server.AcceptTcpClient();

            NetworkStream stream = client.GetStream();

            byte[] buffer = new byte[1024];
            int count = stream.Read(buffer, 0, buffer.Length);

            string message = Encoding.UTF8.GetString(buffer, 0, count);

            IPEndPoint clientIP = (IPEndPoint)client.Client.RemoteEndPoint;

            Console.WriteLine($"О {DateTime.Now:HH:mm} від {clientIP.Address} отримано рядок: {message}");

            string answer = "Привіт, клієнт!";

            byte[] data = Encoding.UTF8.GetBytes(answer);

            stream.Write(data, 0, data.Length);

            client.Close();
            server.Stop();
        }
    }
}