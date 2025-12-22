using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
namespace sales_buy
{
    public static class InvoiceSender
    {
        public static async Task<string> SendSignedInvoiceAsync(string signedJsonJwt)
        {
            using (var client = new HttpClient())
            {
                string apiUrl = Properties.Settings.Default.apiUrl;

                var content = new StringContent($"\"{signedJsonJwt}\"", Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync(apiUrl, content);
                string result = await response.Content.ReadAsStringAsync();

                return $"Status: {(int)response.StatusCode}\n\n{result}";
            }
        }
    }
}
