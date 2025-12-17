using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SoccerMatchesApp.Models
{
    public class ApiResponse
    {
        [JsonPropertyName("data")]
        public DataWrapper Data { get; set; }
    }

    public class DataWrapper
    {
        [JsonPropertyName("events")]
        public List<Event> Events { get; set; }
    }

    public class Event
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("eventCode")]
        public string EventCode { get; set; }

        [JsonPropertyName("eventDate")]
        public string EventDate { get; set; }

        [JsonPropertyName("showTime")]
        public string ShowTime { get; set; }

        [JsonPropertyName("isLive")]
        public bool IsLive { get; set; }

        [JsonPropertyName("realKickoffTime")]
        public string RealKickoffTime { get; set; }

        [JsonPropertyName("awayTeam")]
        public Team AwayTeam { get; set; }

        [JsonPropertyName("homeTeam")]
        public Team HomeTeam { get; set; }

        [JsonPropertyName("tournament")]
        public Tournament Tournament { get; set; }
    }

    public class Team
    {
        [JsonPropertyName("teamName")]
        public string TeamName { get; set; }
    }

    public class Tournament
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("tournamentName")]
        public string TournamentName { get; set; }

        [JsonPropertyName("tournamentInfo")]
        public string TournamentInfo { get; set; }
    }
}
