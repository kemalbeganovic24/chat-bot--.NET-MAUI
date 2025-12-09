using System.Collections.ObjectModel;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Maui.Devices;

namespace ChatBot;

public class ChatViewModel
{
    public ObservableCollection<ChatMessage> Messages { get; set; } = new();

    private readonly HttpClient _http = new HttpClient();
    private readonly string apiUrl;

    public ChatViewModel()
    {

        string host = DeviceInfo.Platform == DevicePlatform.Android
        ? "10.0.2.2" // Android Emulator
        : DeviceInfo.Platform == DevicePlatform.iOS || DeviceInfo.Platform == DevicePlatform.MacCatalyst
        ? "192.168.0.25" // Zamijenite sa VAŠOM lokalnom IP adresom za iOS/Fizički Android
        : "localhost";  // Windows/Mac App

        apiUrl = $"http://{host}:8000/chat";
    }

    public async Task SendMessage(string message)
    {
        if (string.IsNullOrWhiteSpace(message))
            return;

        Messages.Add(new ChatMessage { Text = message, IsUser = true });
        var typingMessage = new ChatMessage { Text = "AI piše...", IsUser = false };
        Messages.Add(typingMessage);

        var json = JsonSerializer.Serialize(new { message });
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        try
        {
            var response = await _http.PostAsync(apiUrl, content);
            response.EnsureSuccessStatusCode();

            var replyJson = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(replyJson);
            string reply = doc.RootElement.GetProperty("response").GetString()
                           ?? "Greška: AI nije poslao odgovor";

            int index = Messages.IndexOf(typingMessage);
            if (index >= 0)
                Messages[index].Text = reply;
        }
        catch (HttpRequestException hre)
        {
            int index = Messages.IndexOf(typingMessage);
            if (index >= 0)
                Messages[index].Text = "Connection Failure: " + hre.Message;
        }
        catch (System.Exception ex)
        {
            int index = Messages.IndexOf(typingMessage);
            if (index >= 0)
                Messages[index].Text = "Greška: " + ex.Message;
        }
    }
}
