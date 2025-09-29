using System;
using System.Net.Sockets;
using System.Text;

class Program
{
    static void Main()
    {
        Console.Write("Enter server IP (default 127.0.0.1): ");
        string ip = Console.ReadLine();
        if (string.IsNullOrEmpty(ip)) ip = "127.0.0.1";

        Console.Write("Enter port (default 5000): ");
        string portInput = Console.ReadLine();
        int port = string.IsNullOrEmpty(portInput) ? 5000 : int.Parse(portInput);

        try
        {
            TcpClient client = new TcpClient(ip, port);
            NetworkStream stream = client.GetStream();
            Console.WriteLine("✅ Connected to server!");

            byte[] buffer = new byte[1024];
            StringBuilder responseBuilder = new StringBuilder();

            while (true)
            {
                Console.Write("Enter message (e.g., SetA-Two) or 'exit' to quit: ");
                string message = Console.ReadLine();
                if (message.ToLower() == "exit") break;

                string encMessage = Encrypt(message) + "\n"; // add delimiter
                byte[] data = Encoding.UTF8.GetBytes(encMessage);
                stream.Write(data, 0, data.Length);

                // Read server response(s)
                while (true)
                {
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break;

                    string encResponse = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    responseBuilder.Append(encResponse);

                    if (!responseBuilder.ToString().Contains("\n")) continue;

                    string[] responses = responseBuilder.ToString().Split('\n', StringSplitOptions.RemoveEmptyEntries);
                    responseBuilder.Clear();

                    foreach (var encResp in responses)
                    {
                        string resp = Decrypt(encResp.Trim());
                        Console.WriteLine("Server: " + resp);
                    }
                    break; // exit after receiving all messages for one request
                }
            }

            client.Close();
            Console.WriteLine("❌ Disconnected from server");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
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
