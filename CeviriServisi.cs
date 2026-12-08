using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace YMH219_Translator
{
    public class CeviriServisi
    {
        private readonly HttpClient _httpClient;

        public CeviriServisi()
        {
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(15);
        }

        public async Task<string> CevirAsync(string metin, string kaynakDil, string hedefDil)
        {
            if (string.IsNullOrWhiteSpace(metin))
                throw new ArgumentException("Lütfen çevrilecek bir metin girin.");

            if (kaynakDil == hedefDil)
                return metin;

            string kodlanmisMetin = Uri.EscapeDataString(metin);
            string url = $"https://api.mymemory.translated.net/get?q={kodlanmisMetin}&langpair={kaynakDil}|{hedefDil}";

            try
            {
                HttpResponseMessage yanit = await _httpClient.GetAsync(url);
                yanit.EnsureSuccessStatusCode();

                string jsonVerisi = await yanit.Content.ReadAsStringAsync();

                using JsonDocument doc = JsonDocument.Parse(jsonVerisi);
                JsonElement root = doc.RootElement;

                if (root.TryGetProperty("responseData", out JsonElement responseData) &&
                    responseData.TryGetProperty("translatedText", out JsonElement translatedText))
                {
                    return translatedText.GetString() ?? "Çeviri sonucu boş döndü.";
                }

                throw new Exception("API yanıtından çeviri metni okunamadı.");
            }
            catch (HttpRequestException)
            {
                throw new Exception("Ağ bağlantısı kurulamadı. İnternet bağlantınızı kontrol edin.");
            }
            catch (TaskCanceledException)
            {
                throw new Exception("Sunucu yanıt vermedi (Zaman aşımı). Tekrar deneyin.");
            }
            catch (JsonException)
            {
                throw new Exception("Servisten gelen JSON verisi çözümlenemedi.");
            }
        }
    }
}