namespace CultureApi.Models
{
    public class TrackSearchResult : ISearchResult
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Artist { get; set; }
        public string Album { get; set; }
        public string ReleaseDate { get; set; }
    }
}
