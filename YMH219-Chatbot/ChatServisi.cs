using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace YMH219_Chatbot
{
    public class Mesaj
    {
        [JsonPropertyName("role")]
        public string Role { get; set; } = string.Empty;

        [JsonPropertyName("content")]
        public string Content { get; set; } = string.Empty;
    }

    public class OllamaIstek
    {
        [JsonPropertyName("model")]
        public string Model { get; set; } = "qwen2.5:3b";

        [JsonPropertyName("messages")]
        public List<Mesaj> Messages { get; set; } = new List<Mesaj>();

        [JsonPropertyName("stream")]
        public bool Stream { get; set; } = false;
    }

    public class OllamaYanit
    {
        [JsonPropertyName("message")]
        public Mesaj? Message { get; set; }
    }

    public class ChatServisi
    {
        private readonly HttpClient _httpClient;
        private readonly List<Mesaj> _gecmis;
        private readonly string _modelAdi;
        private const string OllamaUrl = "http://localhost:11434/api/chat";

        public ChatServisi(string modelAdi = "qwen2.5:3b")
        {
            _modelAdi = modelAdi;
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromMinutes(2)
            };
            _gecmis = new List<Mesaj>
            {
                new Mesaj
                {
                    Role = "system",
                    Content = "Sen yardımsever, kısa, anlaşılır ve yalnızca Türkçe cevap veren bir asistansın."
                }
            };
        }

        public async Task<string> MesajGonderAsync(string kullaniciMesaji)
        {
            _gecmis.Add(new Mesaj { Role = "user", Content = kullaniciMesaji });

            var istekVerisi = new OllamaIstek
            {
                Model = _modelAdi,
                Messages = _gecmis,
                Stream = false
            };

            try
            {
                string jsonIcerik = JsonSerializer.Serialize(istekVerisi);
                var content = new StringContent(jsonIcerik, Encoding.UTF8, "application/json");
                HttpResponseMessage response = await _httpClient.PostAsync(OllamaUrl, content);

                if (!response.IsSuccessStatusCode)
                {
                    _gecmis.RemoveAt(_gecmis.Count - 1);
                    return $"[Hata]: Servisten yanıt alınamadı (Durum Kodu: {(int)response.StatusCode}).";
                }

                string yanitJson = await response.Content.ReadAsStringAsync();
                var ollamaYanit = JsonSerializer.Deserialize<OllamaYanit>(yanitJson);
                string botCevabi = ollamaYanit?.Message?.Content ?? "Boş yanıt döndü.";

                _gecmis.Add(new Mesaj { Role = "assistant", Content = botCevabi });
                return botCevabi;
            }
            catch (HttpRequestException)
            {
                _gecmis.RemoveAt(_gecmis.Count - 1);
                return "[Bağlantı Hatası]: Ollama servisine ulaşılamadı. Lütfen Ollama'nın açık olduğundan emin olun.";
            }
            catch (TaskCanceledException)
            {
                _gecmis.RemoveAt(_gecmis.Count - 1);
                return "[Zaman Aşımı]: Modelden yanıt gelmesi çok uzun sürdü.";
            }
            catch (Exception ex)
            {
                _gecmis.RemoveAt(_gecmis.Count - 1);
                return $"[Beklenmeyen Hata]: {ex.Message}";
            }
        }

        public void GecmisiTemizle()
        {
            _gecmis.Clear();
            _gecmis.Add(new Mesaj
            {
                Role = "system",
                Content = "Sen sadece Türkçe konuşan bir asistansın. Asla Çince, İngilizce veya başka dil kullanma. Kullanıcının adını tam olarak yazdığı gibi hatırla, değiştirme. Kısa ve net cevap ver."
            });
        }
    }
}