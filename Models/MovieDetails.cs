using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CultureApi.Models
{
    public class MovieDetails : IDetails
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string Title { get; set; }
        public string Overview { get; set; }
        public string Director { get; set; }
        public List<string> Genre { get; set; } = new List<string>();
    }
}