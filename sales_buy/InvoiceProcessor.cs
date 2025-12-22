using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Xml;
using System.Xml.Linq;
namespace sales_buy
{
    class InvoiceProcessor
    {
        private string xmlDirectory = @"C:\InvoicesXML";
        private string responseDirectory = @"C:\InvoicesXML\Responses";

        private string clientId = Properties.Settings.Default.clientId;
        private string secretKey = Properties.Settings.Default.secretKey;
        private string incomeSource = (Properties.Settings.Default.incomeSource).ToString();

        public string GenerateUBLXml(int invoiceId)
        {
            string xmlFilePath = Path.Combine(xmlDirectory, $"Invoice_{invoiceId}.xml");

            if (!Directory.Exists(xmlDirectory))
                Directory.CreateDirectory(xmlDirectory);

            // ⚠️ هذا مجرد نموذج، عدّله حسب UBL الحقيقي لاحقًا
            var doc = new XDocument(
                new XElement("Invoice",
                    new XElement("InvoiceNumber", invoiceId),
                    new XElement("IssueDate", DateTime.Now.ToString("yyyy-MM-dd")),
                    new XElement("Seller", "Company Name"),
                    new XElement("Buyer", "Customer Name"),
                    new XElement("TotalAmount", "100.00")
                )
            );

            doc.Save(xmlFilePath);
            return xmlFilePath;
        }

        public async Task<string> SendToERTAsync(string xmlPath)
        {
            if (!Directory.Exists(responseDirectory))
                Directory.CreateDirectory(responseDirectory);

            var handler = new HttpClientHandler();
            using (var client = new HttpClient(handler))
            {
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Add("client_id", clientId);
                client.DefaultRequestHeaders.Add("client_secret", secretKey);
                client.DefaultRequestHeaders.Add("source", incomeSource);

                var content = new MultipartFormDataContent();
                content.Add(new StringContent("1.0"), "invoice_version");
                content.Add(new StringContent("xml"), "invoice_type");
                content.Add(new ByteArrayContent(File.ReadAllBytes(xmlPath)), "file", Path.GetFileName(xmlPath));

                HttpResponseMessage response = await client.PostAsync("https://invoicing.jo/api/invoices", content);
                string responseText = await response.Content.ReadAsStringAsync();

                string responsePath = Path.Combine(responseDirectory, $"Response_{Path.GetFileNameWithoutExtension(xmlPath)}.json");
                File.WriteAllText(responsePath, responseText);

                return responseText;
            }
        }
    }
}

