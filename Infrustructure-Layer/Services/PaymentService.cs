using Application_Layer.DTOs.IzbDTOs;
using Application_Layer.Interfaces;
using Infrustructure_Layer.Settings;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Org.BouncyCastle.Asn1.X509;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Infrustructure_Layer.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly HttpClient _httpClient;
        private readonly IzbSettings _settings;
        private readonly IMemoryCache _cache;
        private readonly IDataAccess _db;

        private const string connectionStringName = "SqlDb";
        private const string TOKEN_CACHE_KEY = "IZB_ACCESS_TOKEN";

        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        public PaymentService(
     IOptions<IzbSettings> settings,
     IMemoryCache cache,
     IDataAccess db)
        {
            _settings = settings.Value ?? throw new ArgumentNullException(nameof(settings));
            _cache = cache;
            _db = db;

            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback =
                    HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            };

            _httpClient = new HttpClient(handler);

            _httpClient.BaseAddress = new Uri(_settings.BaseUrl);

            _httpClient.Timeout = TimeSpan.FromSeconds(60);

            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
        }
        public async Task<string> GetTokenAsync()
        {
            if (_cache.TryGetValue(TOKEN_CACHE_KEY, out string cachedToken))
                return cachedToken;

            if (string.IsNullOrWhiteSpace(_settings.BaseUrl) ||
                string.IsNullOrWhiteSpace(_settings.ClientId) ||
                string.IsNullOrWhiteSpace(_settings.ClientSecret))
            {
                throw new InvalidOperationException("IZB settings are missing (BaseUrl / ClientId / ClientSecret).");
            }

            var request = new IzbAuthRequest
            {
                client_id = _settings.ClientId,
                client_secret = _settings.ClientSecret,
                grant_type = "client_credentials"
            };

            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("/api/v1/fra/auth/token", content);

            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"IZB Auth failed: {(int)response.StatusCode} - {responseBody}");

            var result = JsonSerializer.Deserialize<IzbAuthResponse>(responseBody, _jsonOptions);

            if (result == null || string.IsNullOrEmpty(result.access_token))
                throw new Exception("Failed to retrieve IZB token");

            var token = result.access_token;

            _cache.Set(
                TOKEN_CACHE_KEY,
                token,
                TimeSpan.FromSeconds(result.expires_in - 60)
            );

            return token;
        }

        public async Task<VerifyAccountResponse> VerifyAccountAsync(VerifyAccountRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            if (string.IsNullOrWhiteSpace(_settings.BaseUrl))
                throw new InvalidOperationException("IZB BaseUrl is missing in configuration.");

            var token = await GetTokenAsync();

            var json = JsonSerializer.Serialize(request);

            var url = $"{_settings.BaseUrl}/api/v1/fra/kyc/verify";

            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, url);

            httpRequest.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            httpRequest.Content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.SendAsync(httpRequest);

            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"IZB VerifyAccount failed: {(int)response.StatusCode} - {responseBody}");

            var result = JsonSerializer.Deserialize<VerifyAccountResponse>(
                responseBody,
                _jsonOptions);

            if (result == null)
                throw new Exception("IZB VerifyAccount returned empty response");

            return result;
        }
        public async Task<CreateBatchResponse> CreateBatchFromBCLAsync(string bclnumber)
        {
            try
            {
                var jsonResult = await _db.LoadDataAsync<string, dynamic>(
                    "dbo.sp_GetBCLDetails",
                    new { bclnumber = bclnumber },
                    connectionStringName,
                    true);

                var jsonString = jsonResult.FirstOrDefault();

                if (string.IsNullOrEmpty(jsonString))
                    throw new Exception($"BCL number not found: {bclnumber}");

                var batchRequest = Newtonsoft.Json.JsonConvert.DeserializeObject<CreateBatchRequest>(jsonString);
                batchRequest.reference = $"FRA-{bclnumber}-{Guid.NewGuid().ToString("N").Substring(0, 8)}";

                var result = await CreateBatchAsync(batchRequest, bclnumber);

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to create batch from BCL {bclnumber}: {ex.Message}", ex);
            }
        }
        public async Task<CreateBatchResponse> CreateBatchAsync(CreateBatchRequest request, string bclnumber)
        {
            var token = await GetTokenAsync();

            var json = JsonSerializer.Serialize(request);
            

            var httpRequest = new HttpRequestMessage(
                HttpMethod.Post,
                "/api/v1/fra/batch/create");

            httpRequest.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            httpRequest.Content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.SendAsync(httpRequest);

            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode || request.transactions == null || !request.transactions.Any())
            {
                var errorObj = JsonSerializer.Deserialize<JsonElement>(responseBody);

                var message = errorObj.GetProperty("message").GetString();

                throw new Exception(message);
                // return JsonSerializer.Deserialize<CreateBatchResponse>(responseBody);
            }

            Console.WriteLine(response.StatusCode);
            Console.WriteLine(responseBody);

            var statusCode = response.StatusCode.ToString();
            var status = response.IsSuccessStatusCode ? "InProgress" : "Failed";

            string resultDescription = null;

            foreach (var trx in request.transactions)
            {
                var singleRequest = new
                {
                    reference = request.reference,
                    count = request.count,
                    region_code = request.region_code,
                    service_id = request.service_id,
                    total_amount = request.total_amount,
                    transactions = new[] { trx }
                };

                var singleJson = JsonSerializer.Serialize(singleRequest);

                await _db.SaveDataAsync("SP_InsertPaymentLog", new
                {
                    Reference = request.reference,
                    BCLNumber = bclnumber,
                    RequestPayload = singleJson,
                    ResponsePayload = responseBody,
                    StatusCode = statusCode,
                    ResultCode = "",
                    ResultDescription = resultDescription,
                    Status = status,
                    sTranNo = trx.prcn_number
                }, connectionStringName, true);
            }

            response.EnsureSuccessStatusCode();

            return JsonSerializer.Deserialize<CreateBatchResponse>(responseBody);
        }

        public async Task HandleCallbackAsync(PaymentCallbackRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            var exists = await _db.LoadDataAsync<int, dynamic>(
                "SP_CheckPaymentExists",
                new { PRCNNumber = request.prcn_number, Reference = request.reference },
                connectionStringName,
                true);

            if (exists.FirstOrDefault() == 0)
                throw new Exception($"Payment not found for PRCN: {request.prcn_number} with Reference: {request.reference}");

            var status = request.status_code == 200 ? "Success" : "Failed";

            await _db.SaveDataAsync(
                "SP_UpdatePaymentStatus",
                new
                {
                    PRCNNumber = request.prcn_number,
                    Reference = request.reference,
                    Status = status,
                    StatusCode = request.status_code
                },
                connectionStringName,
                true
            );
        }
    } 
}
