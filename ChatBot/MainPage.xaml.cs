using Microsoft.Maui.Controls;
using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ChatBot;

public partial class MainPage : ContentPage
{
    private readonly HttpClient _http = new HttpClient();
    private readonly string apiUrl;

    public MainPage()
    {
        InitializeComponent();

#if ANDROID
        apiUrl = "http://10.0.2.2:8000/chat";   // Android emulator
#else
        apiUrl = "http://localhost:8000/chat";  // Windows
#endif
    }

    private async void OnSendClicked(object sender, EventArgs e)
    {
        string message = MessageEntry.Text?.Trim();

        if (string.IsNullOrWhiteSpace(message))
        {
            ResponseLabel.Text = "Upiši tekst!";
            return;
        }

        ResponseLabel.Text = "AI piše...";

        try
        {
            var json = JsonSerializer.Serialize(new { message });
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _http.PostAsync(apiUrl, content);
            response.EnsureSuccessStatusCode();

            var replyJson = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(replyJson);

            string reply = doc.RootElement.GetProperty("response").GetString();

            // Prikaz odgovora
            Device.BeginInvokeOnMainThread(() =>
            {
                ResponseLabel.Text = reply;
            });
        }
        catch (Exception ex)
        {
            Device.BeginInvokeOnMainThread(() =>
            {
                ResponseLabel.Text = "Connection Failure: " + ex.Message;
            });
        }
    }
}
