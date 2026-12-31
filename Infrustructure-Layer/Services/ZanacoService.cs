using Application_Layer.DTOs;
using Application_Layer.Interfaces;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Security;
using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Infrustructure_Layer.Services
{
    public class ZanacoService : IZanacoService
    {
        private readonly IConfiguration _config;
        private readonly IHttpClientFactory _httpClientFactory;

        private static string? _cachedAccessToken;
        private static DateTime _tokenExpiry = DateTime.MinValue;
        private static readonly object _tokenLock = new object();

        public ZanacoService(IConfiguration config, IHttpClientFactory httpClientFactory)
        {
            _config = config;
            _httpClientFactory = httpClientFactory;
        }

        // ===============================
        // PUBLIC METHODS
        // ===============================
        public async Task<string> SendBankTransferAsync(
    string debitAccount,
    string creditAccount,
    string externalTranRef,
    string amount,
    string name,
    string address,
    string bicCode
)
        {
            var body = new
            {
                debitAccount = debitAccount,
                creditAccount = creditAccount,
                externalTranRef = externalTranRef,
                ccy = "ZMW",
                amount = amount,
                valueDate = DateTime.UtcNow.ToString("yyyy-MM-dd"),
                paymentDetails = "Payment to bank",
                name = name,
                address = address,
                bicCode = bicCode
            };

            // 1️⃣ Minified JSON
            string jsonBody = JsonConvert.SerializeObject(body, Formatting.None);

            // 2️⃣ Sign EXACT JSON
            string signature = SignPayload(jsonBody);

            // 3️⃣ Get token
            string token = await GetAccessTokenAsync();

            // 4️⃣ Call Zanaco API
            using var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            client.DefaultRequestHeaders.Add("signature", signature);

            var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            string url = "https://uat-zws.zanaco.co.zm/zws-fcubs-service/api/v1/flex/fundsTransfer";

            var response = await client.PostAsync(url, content);
            var responseString = await response.Content.ReadAsStringAsync();

            // 5️⃣ Return REAL response from Zanaco
            return responseString;
        }






        public async Task<VerifyCustomerResponse> VerifyCustomerAsync(string instId, string accountNumber)
        {
            string url = _config["Zanaco:NameLookupUrl"];

            var payload = new
            {
                instId = instId,
                accountNumber = accountNumber
            };

            string jsonBody = JsonConvert.SerializeObject(payload, Formatting.None);

            string signature = SignPayload(jsonBody);
            string accessToken = await GetAccessTokenAsync();

            using var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Clear();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            client.DefaultRequestHeaders.Add("signature", signature);

            var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(url, content);
            var responseString = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Zanaco VerifyCustomer error: {response.StatusCode} - {responseString}");

            var parsed = JObject.Parse(responseString);
            var res = parsed["response"];

            return new VerifyCustomerResponse
            {
                RespCode = res?["respCode"]?.ToString(),
                RespDesc = res?["respDesc"]?.ToString(),
                Name = res?["name"]?.ToString(),
                AccountNumber = res?["accountNumber"]?.ToString(),
                InstitutionId = res?["instId"]?.ToString(),
                InstitutionName = res?["instName"]?.ToString(),
                RRN = res?["rrn"]?.ToString(),
                Timestamp = DateTime.TryParse(parsed?["timestamp"]?.ToString(), out var ts) ? ts : DateTime.Now
            };
        }

        // ===============================
        // TOKEN HANDLING
        // ===============================

        public async Task<string> GetAccessTokenAsync()
        {
            lock (_tokenLock)
            {
                if (!string.IsNullOrEmpty(_cachedAccessToken) && DateTime.UtcNow < _tokenExpiry)
                    return _cachedAccessToken!;
            }

            string url = _config["Zanaco:AuthUrl"];

            var payload = new
            {
                apiKey = _config["Zanaco:ApiKey"],
                grantType = "login",
                accessKey = _config["Zanaco:AccessKey"],
                apiSecret = _config["Zanaco:ApiSecret"]
            };

            string jsonBody = JsonConvert.SerializeObject(payload, Formatting.None);
            string signature = SignPayload(jsonBody);

            using var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            client.DefaultRequestHeaders.Add("signature", signature);

            var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(url, content);
            var responseString = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception("Failed to get token: " + responseString);

            var tokenJson = JObject.Parse(responseString);

            string token = tokenJson["response"]?["accessToken"]?.ToString()
                           ?? throw new Exception("Token not found in Zanaco response");

            int expiresIn = tokenJson["response"]?["expiresIn"]?.Value<int>() ?? 300;

            lock (_tokenLock)
            {
                _cachedAccessToken = token;
                _tokenExpiry = DateTime.UtcNow.AddSeconds(expiresIn - 30); // safety margin
            }

            return token;
        }

        // ===============================
        // SIGNING
        // ===============================

        private string SignPayload(string payload)
        {
            var keyPathConfig = _config["Zanaco:PrivateKeyPath"];
            var privateKeyPath = Path.IsPathRooted(keyPathConfig)
                ? keyPathConfig
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, keyPathConfig);

            if (!File.Exists(privateKeyPath))
                throw new FileNotFoundException("Private key file not found at: " + privateKeyPath);

            object pemObject;
            using (var reader = File.OpenText(privateKeyPath))
                pemObject = new PemReader(reader).ReadObject();

            RsaPrivateCrtKeyParameters rsaParams =
                pemObject is AsymmetricCipherKeyPair kp
                    ? (RsaPrivateCrtKeyParameters)kp.Private
                    : (RsaPrivateCrtKeyParameters)pemObject;

            var rsaParameters = DotNetUtilities.ToRSAParameters(rsaParams);

            using var rsa = RSA.Create();
            rsa.ImportParameters(rsaParameters);

            // 🔥 Zanaco spec: SHA256withRSA over UTF8 JSON directly
            byte[] data = Encoding.UTF8.GetBytes(payload);

            byte[] signatureBytes = rsa.SignData(
                data,
                HashAlgorithmName.SHA256,
                RSASignaturePadding.Pkcs1
            );

            return Convert.ToBase64String(signatureBytes);
        }



    }
}
