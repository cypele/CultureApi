using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace CultureApi.Models
{
    public class TVSeriesDetails : IDetails
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Title { get; set; }

        [JsonProperty("overview")]
        public string Overview { get; set; }

        [JsonProperty("origin_country")]
        public List<string> origin_country { get; set; } = new List<string>();

        public List<string> Genre { get; set; } = new List<string>();
    }
}
