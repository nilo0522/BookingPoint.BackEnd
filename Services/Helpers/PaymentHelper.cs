using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;

namespace HotelBooking.API.Services.Helpers;

public static class PaymentHelper
{
    private static readonly string[] PropertyOrder =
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

    public static string ConcatValues(string jsonBody)
    {
        var node = JsonNode.Parse(jsonBody)!;
        var sb = new StringBuilder();

        foreach (var propPath in PropertyOrder)
        {
            var parts = propPath.Split('.');
            JsonNode? valueNode = parts.Length == 2
                ? node[parts[0]]?[parts[1]]
                : node[parts[0]];

            var value = valueNode?.ToString();
            sb.Append(string.IsNullOrEmpty(value) ? "-" : value);
        }

        return sb.ToString();
    }

    public static string GenerateSha256Signature(string input, string key)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(key));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(input));
        return BitConverter.ToString(hash).Replace("-", "").ToLower();
    }

    public static bool VerifySha256Signature(string input, string key, string signature)
    {
        var computed = GenerateSha256Signature(input, key);
        return string.Equals(computed, signature, StringComparison.OrdinalIgnoreCase);
    }
}
