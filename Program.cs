using System;
using GameServer.Data;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace GameServer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IPEndPoint localEP = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 3000);
            Socket listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            try
            {
                listener.Bind(localEP);
                listener.Listen(10);
                Console.WriteLine("Сервер запущено. Очікуємо підключень...");

                while (true)
                {
                    Socket handler = listener.Accept();
                    Console.WriteLine($"Client connected: {handler.RemoteEndPoint}");

                    HandleClient(handler);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка сервера: {ex.Message}");
            }
        }

        static void HandleClient(Socket handler)
        {
            byte[] buffer = new byte[4096]; 

            try
            {
                while (true)
                {
                    int bytesRead = handler.Receive(buffer);

                    if (bytesRead == 0) break; 

                    string command = Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim();
                    Console.WriteLine($"Command: {command}");

                    string response = ProcessCommand(command);
                    handler.Send(Encoding.UTF8.GetBytes(response));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                handler.Shutdown(SocketShutdown.Both);
                handler.Close();
                Console.WriteLine("Client disconnected\n");
            }
        }

        static string ProcessCommand(string command)
        {
            switch (command)
            {
                case "get_games":
                    return GetGamesJson();
                default:
                    return JsonSerializer.Serialize(new { error = "Невідома команда" });
            }
        }

        static string GetGamesJson()
        {
            var testGames = new List<object>
    {
        new {
            Id = 1,
            Name = "Тестова Гра",
            Description = "Зв'язок працює!",
            Price = 99.99,
            YearOfRelease = 2026
        }
    };
            return JsonSerializer.Serialize(testGames);
        }
    }
}