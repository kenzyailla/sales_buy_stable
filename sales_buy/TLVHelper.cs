using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sales_buy
{
    public static class TLVHelper
    {
        //    public static string Encode(string seller, string taxNumber, string invoiceDate, string total, string taxAmount)
        //    {
        //        return Convert.ToBase64String(CombineTLV(
        //            EncodeTLV(1, seller),
        //            EncodeTLV(2, taxNumber),
        //            EncodeTLV(3, invoiceDate),
        //            EncodeTLV(4, total),
        //            EncodeTLV(5, taxAmount)
        //        ));
        //    }

        //    private static byte[] EncodeTLV(int tag, string value)
        //    {
        //        byte[] valueBytes = Encoding.UTF8.GetBytes(value);
        //        byte[] tlv = new byte[2 + valueBytes.Length];

        //        tlv[0] = (byte)tag;
        //        tlv[1] = (byte)valueBytes.Length;

        //        Buffer.BlockCopy(valueBytes, 0, tlv, 2, valueBytes.Length);

        //        return tlv;
        //    }

        //    private static byte[] CombineTLV(params byte[][] arrays)
        //    {
        //        int length = 0;
        //        foreach (var arr in arrays)
        //            length += arr.Length;

        //        byte[] result = new byte[length];
        //        int offset = 0;

        //        foreach (var arr in arrays)
        //        {
        //            Buffer.BlockCopy(arr, 0, result, offset, arr.Length);
        //            offset += arr.Length;
        //        }

        //        return result;
        //    }
        //الجديدة يمكن حذفها اذا ما زبطت العملية 

        public static string GenerateTLV(string sellerName, string taxNumber, DateTime invoiceDate, decimal totalAmount, decimal totalTax)
        {
            // تحويل كل القيم إلى string بصيغة صحيحة
            string invoiceDateStr = invoiceDate.ToString("yyyy-MM-ddTHH:mm:ss");
            string totalStr = totalAmount.ToString("F2");
            string taxStr = totalTax.ToString("F2");

            // استخدام Encode الموجودة لديك
            return Encode(sellerName, taxNumber, invoiceDateStr, totalStr, taxStr);
        }

        public static string Encode(string seller, string taxNumber, string invoiceDate, string total, string taxAmount)
        {
            return Convert.ToBase64String(CombineTLV(
                EncodeTLV(1, seller),
                EncodeTLV(2, taxNumber),
                EncodeTLV(3, invoiceDate),
                EncodeTLV(4, total),
                EncodeTLV(5, taxAmount)
            ));
        }

        private static byte[] EncodeTLV(int tag, string value)
        {
            byte[] valueBytes = Encoding.UTF8.GetBytes(value);
            byte[] tlv = new byte[2 + valueBytes.Length];
            tlv[0] = (byte)tag;
            tlv[1] = (byte)valueBytes.Length;
            Buffer.BlockCopy(valueBytes, 0, tlv, 2, valueBytes.Length);
            return tlv;
        }

        private static byte[] CombineTLV(params byte[][] arrays)
        {
            int length = arrays.Sum(a => a.Length);
            byte[] result = new byte[length];
            int offset = 0;
            foreach (var arr in arrays)
            {
                Buffer.BlockCopy(arr, 0, result, offset, arr.Length);
                offset += arr.Length;
            }
            return result;
        }
    }
}
