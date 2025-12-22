using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Windows.Forms;

namespace sales_buy
{
    class ERTAuthTest
    {
        public static async Task TestConnectionAsync()
        {
            string clientId = Properties.Settings.Default.clientId;
            string secretKey = Properties.Settings.Default.secretKey;
            string incomeSource = "275570"; // أو التسلسل الحقيقي

            string apiUrl = "backend.jofotara.gov.jo/core/invoices/submit";

            // محتوى JSON وهمي لفاتورة بسيطة ومشفرة Base64 (غير حقيقية)
            string fakeBase64Invoice = Convert.ToBase64String(Encoding.UTF8.GetBytes("<Invoice>اختبار</Invoice>"));

            string jsonRequest = $@"{{
            ""invoice"": ""{fakeBase64Invoice}"",
            ""invoiceHashAlgorithm"": ""SHA256"",
            ""incomeSource"": ""{incomeSource}""
        }}";

            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Add("Client-Id", clientId);
                client.DefaultRequestHeaders.Add("Secret-Key", secretKey);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                try
                {
                    var response = await client.PostAsync(apiUrl, content);
                    string result = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("✅ الاتصال ناجح:\n" + result, "نتيجة الاتصال", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        File.WriteAllText(@"C:\InvoicesXml\LastServerResponse.txt", result, Encoding.UTF8);
                        MessageBox.Show("❌ فشل الاتصال:\n" + result, "نتيجة الاتصال", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("🚨 خطأ أثناء التجربة:\n" + ex.Message);
                }
            }
        }
    }
}
