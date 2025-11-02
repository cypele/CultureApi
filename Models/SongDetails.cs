using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace CultureApi.Models
{
    public class SongDetails : IDetails
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string Title { get; set; }
        public string Artist { get; set; }
        public string Album { get; set; }
        public string ReleaseDate { get; set; }
    }
}