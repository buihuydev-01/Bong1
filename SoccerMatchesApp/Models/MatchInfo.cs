namespace SoccerMatchesApp
{
    public class MatchInfo
    {
        public int RowNumber { get; set; }
        public long MatchId { get; set; }
        public string ShowTime { get; set; }
        public string TournamentName { get; set; }
        public string HomeTeam { get; set; }
        public string AwayTeam { get; set; }
        public string EventCode { get; set; }
        public bool IsLive { get; set; }
    }
}
