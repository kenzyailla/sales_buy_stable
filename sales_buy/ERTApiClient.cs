using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Windows;
using System.Windows.Forms;
using System.IdentityModel.Tokens.Jwt;
using System.Text.Json;
using Newtonsoft.Json;
using RestSharp;
using Newtonsoft.Json.Linq;
using System.Net;

namespace sales_buy
{
   

    public static class ERTApiClient
    {
       

       
        public static async Task<InvoiceResponse> SendXmlToERTAsync(string xmlContent)
        {

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11;
            // 1. بيانات المصادقة
            string clientId = Properties.Settings.Default.clientId.Trim();
            string secretKey = Properties.Settings.Default.secretKey.Trim();

            // 2. عنوان API
            string apiUrl = "https://backend.jofotara.gov.jo/core/invoices/";

            // 3. تحويل XML إلى Base64
            string base64EncodedXml = Convert.ToBase64String(Encoding.UTF8.GetBytes(xmlContent));

            // 4. تجهيز بيانات JSON
            var requestData = new
            {
                invoice = base64EncodedXml
            };

            // 5. إنشاء RestSharp Client و Request
            var client = new RestClient(apiUrl)
            {
                Timeout = -1
            };

            var request = new RestRequest(Method.POST);
            request.AddHeader("Client-Id", clientId);
            request.AddHeader("Secret-Key", secretKey);
            request.AddHeader("Content-Type", "application/json");

            // 6. تحويل الجسم إلى JSON
            string jsonBody = JsonConvert.SerializeObject(requestData);
            request.AddParameter("application/json", jsonBody, ParameterType.RequestBody);

            // 7. إرسال الطلب
            IRestResponse response = await client.ExecuteAsync(request);

            // 8. معالجة الرد
            if (response.StatusCode == HttpStatusCode.OK || response.StatusCode == HttpStatusCode.Created)
            {
                var responseJson = JsonConvert.DeserializeObject<JObject>(response.Content);
                return new InvoiceResponse
                {
                    status = responseJson["status"]?.ToString(),
                    uuid = responseJson["uuid"]?.ToString(),
                    message = responseJson["message"]?.ToString(),
                    validationMessages = responseJson["validationMessages"]?
                        .Select(x => new ValidationMessage
                        {
                            field = x["field"]?.ToString(),
                            message = x["message"]?.ToString()
                        }).ToList() ?? new List<ValidationMessage>()
                };
            }
            else
            {
                return new InvoiceResponse
                {
                    status = "FAILED",
                    message = $"❌ StatusCode: {response.StatusCode}\nContent: {response.Content ?? "لا يوجد محتوى"}",
                    validationMessages = new List<ValidationMessage>()
                };
            }
        }




    }
}


 
   



