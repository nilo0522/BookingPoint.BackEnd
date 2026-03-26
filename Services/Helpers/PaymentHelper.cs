using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace HotelBooking.API.Services.Helpers
{
    public class PaymentHelper
    {
        public static string ConcatValues(string jsonBody)
        {
            JObject paramsObj = JObject.Parse(jsonBody);
            StringBuilder signatureBuilder = new StringBuilder();

            // Exact sequence based on your required format
            string[] propertyOrder =
            {
                "amount",
                "by_method",
                "callback_url",
                "currency",
                "customer.account_number",
                "customer.address",
                "customer.email",
                "customer.name",
                "customer.phone_number",
                "customer.remark",
                "operation_id",
                "passwork",
                "payment_id",
                "return_url",
                "service_id"
            };

            foreach (var propPath in propertyOrder)
            {
                string[] parts = propPath.Split('.');
                JToken valueToken;

                if (parts.Length == 2)
                {
                    var parent = paramsObj[parts[0]] as JObject;
                    valueToken = parent?[parts[1]]!;
                }
                else
                {
                    valueToken = paramsObj[propPath]!;
                }

                if (valueToken == null || string.IsNullOrEmpty(valueToken.ToString()))
                    valueToken = "-";

                signatureBuilder.Append(valueToken.ToString());
            }

            return signatureBuilder.ToString();
        }


        public static string GenerateSha256Signature(string input, string key)
        {
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(key));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(input));
            return BitConverter.ToString(hash).Replace("-", "").ToLower();
        }

        public static bool VerifySha256Signature(string input, string key, string signature)
        {
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(key));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(input));
            var computedSignature = BitConverter.ToString(hash).Replace("-", "").ToLower();
            return computedSignature == signature.ToLower();
        }
    }
}
