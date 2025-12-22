using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace sales_buy
{
    public static class TokenHelper
    {
        public static string GetAccessToken(string clientId, string clientSecret)
        {
            using (var client = new HttpClient())
            {
                var values = new Dictionary<string, string>
            {
                { "grant_type", "client_credentials" },
                { "client_id", clientId },
                { "client_secret", clientSecret }
            };

                var content = new FormUrlEncodedContent(values);
                var response = client.PostAsync("https://api.revenue.gov.jo/token", content).Result;
                var responseString = response.Content.ReadAsStringAsync().Result;

                if (!response.IsSuccessStatusCode)
                    throw new Exception("فشل في توليد التوكن: " + responseString);

                var json = JsonDocument.Parse(responseString);
                return json.RootElement.GetProperty("access_token").GetString();
            }
        }
    }
}
