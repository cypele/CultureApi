using Newtonsoft.Json;

namespace CultureApi.Models

{
    public class TMDbSearchResult<T>
    {
        [JsonProperty("results")]
        public List<T>? Results { get; set; }
    }
}
