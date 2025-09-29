using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

class Program
{
    static Dictionary<string, Dictionary<string, int>> data =
        new Dictionary<string, Dictionary<string, int>>()
        {
            {"SetA", new Dictionary<string,int>{{"One",1},{"Two",2}}},
            {"SetB", new Dictionary<string,int>{{"Three",3},{"Four",4}}},
            {"SetC", new Dictionary<string,int>{{"Five",5},{"Six",6}}},
            {"SetD", new Dictionary<string,int>{{"Seven",7},{"Eight",8}}},
            {"SetE", new Dictionary<string,int>{{"Nine",9},{"Ten",10}}}
        };

    static void Main()
    {
        TcpListener server = new TcpListener(IPAddress.Any, 5000);
        server.Server.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
        server.Start();
        Console.WriteLine("✅ Server started on port 5000...");

        while (true)
        {
            TcpClient client = server.AcceptTcpClient();
            Console.WriteLine("📡 Client connected!");
            Thread t = new Thread(() => HandleClient(client));
            t.Start();
        }
    }

    static void HandleClient(TcpClient client)
    {
        NetworkStream stream = client.GetStream();
        byte[] buffer = new byte[1024];
        StringBuilder messageBuilder = new StringBuilder();

        try
        {
            while (true)
            {
                int byteCount = stream.Read(buffer, 0, buffer.Length);
                if (byteCount == 0)
                {
                    Console.WriteLine("❌ Client disconnected");
                    break;
                }

                string encryptedMessage = Encoding.UTF8.GetString(buffer, 0, byteCount);
                messageBuilder.Append(encryptedMessage);

                // Check for message delimiter '\n'
                string fullMessage = messageBuilder.ToString();
                if (!fullMessage.Contains("\n")) continue;

                string[] messages = fullMessage.Split('\n', StringSplitOptions.RemoveEmptyEntries);
                messageBuilder.Clear(); // clear for next message

                foreach (var encMsg in messages)
                {
                    string message = Decrypt(encMsg.Trim());
                    Console.WriteLine($"📩 Received: {message}");

                    string[] parts = message.Split('-');
                    string response = "EMPTY";

                    if (parts.Length == 2 && data.ContainsKey(parts[0]) &&
                        data[parts[0]].ContainsKey(parts[1]))
                    {
                        int count = data[parts[0]][parts[1]];
                        for (int i = 0; i < count; i++)
                        {
                            response = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
                            string enc = Encrypt(response) + "\n";
                            byte[] dataBytes = Encoding.UTF8.GetBytes(enc);
                            stream.Write(dataBytes, 0, dataBytes.Length);
                            Thread.Sleep(1000);
                        }
                    }
                    else
                    {
                        string enc = Encrypt(response) + "\n";
                        byte[] dataBytes = Encoding.UTF8.GetBytes(enc);
                        stream.Write(dataBytes, 0, dataBytes.Length);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Client disconnected or error: " + ex.Message);
        }
        finally
        {
            client.Close();
        }
    }

    static string Encrypt(string text)
    {
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(text));
    }

    static string Decrypt(string base64)
    {
        return Encoding.UTF8.GetString(Convert.FromBase64String(base64));
    }
}
