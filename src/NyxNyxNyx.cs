using System.Net.Http;
using System.Text.Json;
using System.Net.Http.Json;
using System.Net.Http.Headers;

namespace NyxNyxNyxApi
{
    public class NyxNyxNyx
    {
        private string authToken;
        private readonly HttpClient httpClient;
        private readonly string apiUrl = "https://visage.nyxnyxnyx.com";
        public NyxNyxNyx()
        {
            httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("okhttp/4.9.2");
            httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public async Task<string> Login()
        {
            var response = await httpClient.PostAsync($"{apiUrl}/auth/user", null);
            var content = await response.Content.ReadAsStringAsync();
            var document = JsonDocument.Parse(content);
            if (document.RootElement.TryGetProperty("token", out var tokenElement))
            {
                authToken = tokenElement.GetString();
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authToken);
            }
            return content;
        }

        public async Task<string> SearchAccounts(string name, bool isPro = false)
        {
            var data = JsonContent.Create(new
            {
                name = name,
                pro = isPro
            });
            var response = await httpClient.PostAsync($"{apiUrl}/wisp/accounts/search", data);
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> GetAccountInfo()
        {
            var response = await httpClient.GetAsync($"{apiUrl}/auth/user");
            return await response.Content.ReadAsStringAsync();
        }
      
        public async Task<string> GetMetaHeroes()
        {
            var response = await httpClient.GetAsync($"{apiUrl}/meta/heroes?metrics=win_rate&max_duration_minutes=null&only_ranked=true&quantile=avg&num_dates=3");
            return await response.Content.ReadAsStringAsync();
        }
      
        public async Task<string> GetUserProfile(long steamId)
        {
            var response = await httpClient.GetAsync($"{apiUrl}/bff/profile/{steamId}");
            return await response.Content.ReadAsStringAsync();
        }
    }
}
