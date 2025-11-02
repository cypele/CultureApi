using System.Collections.Generic;
using Newtonsoft.Json;

namespace CultureApi.Models
{
    public class IGDBGameDetails : ISearchResult
    {
        public string Id { get; set; }

        [JsonProperty("Name")]
        public string Title { get; set; }

        [JsonProperty("summary")]
        public string Summary { get; set; }
        public List<Genre> Genres { get; set; }
        public List<InvolvedCompany> InvolvedCompanies { get; set; }
        public string Developer { get; set; }
        public List<string> Genre { get; set; }
    }

    public class Genre
    {
        public string Name { get; set; }
    }

    public class InvolvedCompany
    {
        public Company Company { get; set; }
    }

    public class Company
    {
        public string Name { get; set; }
    }
}
