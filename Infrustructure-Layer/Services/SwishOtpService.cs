using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using Application_Layer.Interfaces;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace Infrustructure_Layer.Services
{
    public class SwishOtpService : ISwishOtpService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _config;

    public SwishOtpService(IHttpClientFactory httpClientFactory, IConfiguration config)
    {
        _httpClientFactory = httpClientFactory;
        _config = config;
    }

    public async Task<bool> SendOtpAsync(string userNumber, string message)
    {
        var client = _httpClientFactory.CreateClient();

        var payload = new
        {
            UserNumber = userNumber,
            Message = message
        };

        var requestJson = JsonConvert.SerializeObject(payload);

        var response = await client.PostAsync(
            _config["Swish:OtpUrl"],
            new StringContent(requestJson, Encoding.UTF8, "application/json")
        );

        var content = await response.Content.ReadAsStringAsync();

        // ✅ Logging (optional)
        Console.WriteLine($"Swish Response: {content}");

        return response.IsSuccessStatusCode;
    }
}


}
