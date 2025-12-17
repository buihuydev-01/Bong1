using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Web;
using SoccerMatchesApp.Models;

namespace SoccerMatchesApp
{
    public class MatchService
    {
        private readonly HttpClient _httpClient;
        private const string API_URL = "https://queen-prod.wwyyuuvv22.com/api";

        public MatchService()
        {
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("accept", "*/*");
            _httpClient.DefaultRequestHeaders.Add("accept-language", "vi-VN,vi;q=0.9,fr-FR;q=0.8,fr;q=0.7,en-US;q=0.6,en;q=0.5");
            _httpClient.DefaultRequestHeaders.Add("origin", "https://sports-sbomaind-play.wwyyuuvv22.com");
            _httpClient.DefaultRequestHeaders.Add("referer", "https://sports-sbomaind-play.wwyyuuvv22.com/");
            _httpClient.DefaultRequestHeaders.Add("user-agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/143.0.0.0 Safari/537.36");
        }

        public async Task<List<MatchInfo>> GetNonLiveMatchesAsync()
        {
            try
            {
                // Build query parameters
                var queryParams = new Dictionary<string, string>
                {
                    ["operationName"] = "EventsQuery",
                    ["variables"] = BuildVariablesJson(),
                    ["extensions"] = BuildExtensionsJson()
                };

                var queryString = string.Join("&", queryParams.Select(kvp => 
                    $"{Uri.EscapeDataString(kvp.Key)}={Uri.EscapeDataString(kvp.Value)}"));

                var requestUrl = $"{API_URL}?{queryString}";

                var response = await _httpClient.GetAsync(requestUrl);
                response.EnsureSuccessStatusCode();

                var jsonContent = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<ApiResponse>(jsonContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (apiResponse?.Data?.Events == null)
                {
                    return new List<MatchInfo>();
                }

                // Filter only non-live matches and convert to MatchInfo
                var nonLiveMatches = apiResponse.Data.Events
                    .Where(e => !e.IsLive)
                    .Select(e => new MatchInfo
                    {
                        MatchId = e.Id,
                        EventCode = e.EventCode,
                        ShowTime = e.ShowTime,
                        HomeTeam = e.HomeTeam?.TeamName ?? "N/A",
                        AwayTeam = e.AwayTeam?.TeamName ?? "N/A",
                        TournamentName = e.Tournament?.TournamentName ?? "N/A",
                        IsLive = e.IsLive
                    })
                    .OrderBy(m => m.ShowTime)
                    .ToList();

                return nonLiveMatches;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi tải dữ liệu từ API: {ex.Message}", ex);
            }
        }

        private string BuildVariablesJson()
        {
            return @"{""query"":{""sport"":""Soccer"",""filter"":{""presetFilter"":""All"",""date"":""Today""},""oddsCategory"":""All"",""timeZone"":""UTC__4"",""lang"":""VI_VN"",""token"":""2vWRTbe6YPRbkKSXebNMq8GR7Row9Q5gMXceVrbb3bbqHzAQjQr2kps/YfShZ0emAjeSt8j5vZPILk1661zKMnnVliq4P52dolrR2CK0ONj3iP6xDcTKQhOrbsLGSyJPnLNwLbDBqcd2QBn61Vn6LANQSQAaEIm0znFTwGJTQmk6JvTALMvRy5mn5Uu5gWRAShGFE/MYSI+0E79iIzjRhnrF+dvJIyddTL/RAxt3n+fGmwpK2PsTMUkn7LjVcvpJZxrEV2Y/24eZY+qFwHwwOQogUhWsFd/1h6ut7FP6bzEHGNl8AoyKLjtlsWdqQzmtVyU/Qao99RMBkwxrIB0DYU8C1OO/LxQ7bL1vsfc8nqMXyPjtE/zWjVgi+oPprZd1Yap1A+9Ob+d8WCsDjS9U6UIezbRFRGiilfFYZD9ama6ZtYN8lczFj1Zy2V7qX0grGgmmq/DbnN4rsssEN7KSlw==""}}";
        }

        private string BuildExtensionsJson()
        {
            return @"{""persistedQuery"":{""version"":1,""sha256Hash"":""21a58973cc890d563921d09e95f3c778c13deb6c4b30720b21f1a668848ecec4""}}";
        }
    }
}
