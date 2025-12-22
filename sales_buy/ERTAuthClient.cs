using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Net.Http;

using System.Text.Json;

namespace sales_buy
{
    class ERTAuthClient
    {
        public static async Task<string> GetJwtTokenAsync(string clientId, string clientSecret)
        {
            using (HttpClient client = new HttpClient())
            {
                var requestData = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("grant_type", "client_credentials"),
                new KeyValuePair<string, string>("client_id", clientId),
                new KeyValuePair<string, string>("client_secret", clientSecret)
            };

                var requestContent = new FormUrlEncodedContent(requestData);
                string tokenUrl = "https://backend.jofotara.gov.jo/connect/token";

                try
                {
                    HttpResponseMessage response = await client.PostAsync(tokenUrl, requestContent);
                    string responseString = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        var tokenData = JsonDocument.Parse(responseString);
                        return tokenData.RootElement.GetProperty("access_token").GetString();
                    }
                    else
                    {
                        throw new Exception("فشل الحصول على التوكن:\n" +
                                            "رمز الحالة: " + response.StatusCode + "\n" +
                                            responseString);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("❌ خطأ أثناء الاتصال للحصول على التوكن:\n" + ex.Message);
                }
            }
        }


    }
    }

