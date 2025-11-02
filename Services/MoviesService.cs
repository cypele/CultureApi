using CultureApi.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace CultureApi.Services
{
    public class MoviesService
    {
        private readonly IMongoCollection<MovieDetails> _moviesCollection;
        
        public MoviesService(IOptions<MongoDBSettings> mongoDBSettings)
        {
            var mongoClient = new MongoClient(mongoDBSettings.Value.ConnectionURI);
            var mongoDatabase = mongoClient.GetDatabase(mongoDBSettings.Value.DataBaseName);
            _moviesCollection = mongoDatabase.GetCollection<MovieDetails>("Movies");
        }

        public async Task<List<MovieDetails>> GetAsync() =>
            await _moviesCollection.Find(_ => true).ToListAsync();

        public async Task CreateAsync(MovieDetails newMovie) =>
            await _moviesCollection.InsertOneAsync(newMovie);
    }
}
