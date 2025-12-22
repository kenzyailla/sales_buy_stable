using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using Newtonsoft.Json;
using System.Net;

namespace sales_buy
{
    public static class ERTApiSender
    {
        public static string SendXmlToERT(string xmlPath, string jwt, string apiUrl)
        {
            try
            {

                string xmlBody = File.ReadAllText(xmlPath, Encoding.UTF8);

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(apiUrl);
                request.Method = "POST";
                request.ContentType = "application/xml";
                request.Headers["Authorization"] = $"Bearer {jwt}";
                request.Timeout = 10000;

                byte[] byteArray = Encoding.UTF8.GetBytes(xmlBody);
                request.ContentLength = byteArray.Length;

                using (Stream dataStream = request.GetRequestStream())
                {
                    dataStream.Write(byteArray, 0, byteArray.Length);
                }

                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    string result = reader.ReadToEnd();
                    return $"✅ تم الإرسال بنجاح:\n{result}";
                }
            }
            catch (WebException ex)
            {
                using (var reader = new StreamReader(ex.Response?.GetResponseStream() ?? Stream.Null))
                {
                    string errorResponse = reader.ReadToEnd();
                    return $"❌ فشل الإرسال:\n{ex.Message}\n\n📄 تفاصيل:\n{errorResponse}";
                }
            }
            catch (Exception ex)
            {
                return $"❌ حدث خطأ غير متوقع:\n{ex.Message}";
            }
        }
    }
}


