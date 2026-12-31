using System;
using System.IO;
using System.Net.Sockets;
using System.Linq;

internal static class TestRabbitMq
{
    public static void Run()
    {
        try
        {
            var envPath = Path.Combine(Directory.GetCurrentDirectory(), ".env");
            var rabbitUrl = "amqp://guest:guest@localhost:5672/";

            if (File.Exists(envPath))
            {
                var lines = File.ReadAllLines(envPath);
                var rabbitLine = lines.FirstOrDefault(l => l.StartsWith("RABBITMQ_URL="));
                if (rabbitLine != null)
                {
                    rabbitUrl = rabbitLine.Split('=')[1].Trim();
                }
            }

            Console.WriteLine($"Checking RabbitMQ at: {rabbitUrl}");

            var uri = new Uri(rabbitUrl);
            var host = uri.Host;
            var port = uri.Port == -1 ? 5672 : uri.Port;

            using (var client = new TcpClient())
            {
                var result = client.BeginConnect(host, port, null, null);
                var success = result.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(2));

                if (!success)
                {
                    throw new Exception("Connection timed out");
                }

                client.EndConnect(result);
                Console.WriteLine("Successfully connected to the RabbitMQ port!");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to reach RabbitMQ.");
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
