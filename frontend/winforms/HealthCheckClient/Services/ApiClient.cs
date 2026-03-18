using HealthCheckClient.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;

namespace HealthCheckClient.Services
{
    public class ApiClient
    {
        private readonly string _baseUrl;
        private readonly HttpClient _httpClient;

        public ApiClient(string baseUrl)
        {
            _baseUrl = baseUrl.TrimEnd('/');
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
        }

        public List<CheckupItemDto> GetCheckups(string patientName, string statusCode)
        {
            var url = $"{_baseUrl}/api/checkups?patientName={Uri.EscapeDataString(patientName ?? "")}&statusCode={Uri.EscapeDataString(statusCode ?? "")}";

            var response = _httpClient.GetAsync(url).GetAwaiter().GetResult();
            var json = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("목록 조회 실패: " + json);
            }

            var items = JsonConvert.DeserializeObject<List<CheckupItemDto>>(json);
            return items ?? new List<CheckupItemDto>();
        }

        public CheckupDetailDto GetCheckupDetail(int id)
        {
            var url = $"{_baseUrl}/api/checkups/{id}";

            var response = _httpClient.GetAsync(url).GetAwaiter().GetResult();
            var json = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("상세 조회 실패: " + json);
            }

            var item = JsonConvert.DeserializeObject<CheckupDetailDto>(json);
            return item;
        }

        public UpdateStatusResponse UpdateStatus(int id, string statusCode)
        {
            var url = $"{_baseUrl}/api/checkups/{id}/status";

            var request = new UpdateStatusRequest
            {
                StatusCode = statusCode
            };

            var body = JsonConvert.SerializeObject(request);
            var content = new StringContent(body, Encoding.UTF8, "application/json");

            var response = _httpClient.PutAsync(url, content).GetAwaiter().GetResult();
            var json = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(
                    "상태 변경 실패\n" +
                    $"URL: {url}\n" +
                    $"REQUEST: {body}\n" +
                    $"RESPONSE: {json}"
                );
            }

            var result = JsonConvert.DeserializeObject<UpdateStatusResponse>(json);
            return result;
        }
    }
}