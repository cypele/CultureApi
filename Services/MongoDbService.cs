using CultureApi.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using System.Reflection;

namespace CultureApi.Services
{
    public class MongoDbService
    {
        private readonly IMongoCollection<MovieDetails> _moviesCollection;
        private readonly IMongoCollection<TVSeriesDetails> _tvseriesCollection;
        private readonly IMongoCollection<SongDetails> _songsCollection;
        private readonly IMongoCollection<AlbumDetails> _albumsCollection;
        private readonly IMongoCollection<GameDetails> _gamesCollection;



        public MongoDbService(IOptions<MongoDBSettings> mongoDBSettings)
        {
            var settings = MongoClientSettings.FromConnectionString(mongoDBSettings.Value.ConnectionURI);
            settings.ServerApi = new ServerApi(ServerApiVersion.V1);

            var mongoClient = new MongoClient(settings);
            var mongoDatabase = mongoClient.GetDatabase(mongoDBSettings.Value.DataBaseName);
            _moviesCollection = mongoDatabase.GetCollection<MovieDetails>("Movies");
            _tvseriesCollection = mongoDatabase.GetCollection<TVSeriesDetails>("TVSeries");
            _songsCollection = mongoDatabase.GetCollection<SongDetails>("Songs");
            _albumsCollection = mongoDatabase.GetCollection<AlbumDetails>("Albums");
            _gamesCollection = mongoDatabase.GetCollection<GameDetails>("Games");

        }

        //Movies
        public async Task<List<MovieDetails>> GetMoviesAsync() =>
            await _moviesCollection.Find(_ => true).ToListAsync();

        public async Task CreateMovieAsync(MovieDetails newMovie) =>
            await _moviesCollection.InsertOneAsync(newMovie);

        public async Task DeleteMovieAsync(string movieId)
        {
            var filter = Builders<MovieDetails>.Filter.Eq(m => m.Id, movieId);
            await _moviesCollection.DeleteOneAsync(filter);
        }


        //TVSeries

        public async Task<List<TVSeriesDetails>> GetTvSeriesAsync() =>
            await _tvseriesCollection.Find(_ => true).ToListAsync();

        public async Task CreateTvSeriesAsync(TVSeriesDetails newTvSeries) =>
            await _tvseriesCollection.InsertOneAsync(newTvSeries);
        public async Task DeleteTVSeriesAsync(string tvSeriesId)
        {
            var filter = Builders<TVSeriesDetails>.Filter.Eq(s => s.Id, tvSeriesId);
            await _tvseriesCollection.DeleteOneAsync(filter);
        }



        //Songs

        public async Task<List<SongDetails>> GetSongsAsync() =>
            await _songsCollection.Find(_ => true).ToListAsync();

        public async Task CreateSongsAsync(SongDetails newSongDetails) =>
            await _songsCollection.InsertOneAsync(newSongDetails);
        public async Task DeleteSongAsync(string songId)
        {
            var filter = Builders<SongDetails>.Filter.Eq(s => s.Id, songId);
            await _songsCollection.DeleteOneAsync(filter);
        }


        //Albums

        public async Task<List<AlbumDetails>> GetAlbumsAsync() =>
            await _albumsCollection.Find(_ => true).ToListAsync();

        public async Task CreateAlbumAsync(AlbumDetails newAlbumDetails) =>
            await _albumsCollection.InsertOneAsync(newAlbumDetails);
        public async Task DeleteAlbumAsync(string albumId)
        {
            var filter = Builders<AlbumDetails>.Filter.Eq(a => a.Id, albumId);
            await _albumsCollection.DeleteOneAsync(filter);
        }


        //Games

        public async Task<List<GameDetails>> GetGamesAsync() =>
            await _gamesCollection.Find(_ => true).ToListAsync();

        public async Task CreateGameAsync(GameDetails newGameDetails) =>
            await _gamesCollection.InsertOneAsync(newGameDetails);

        public async Task DeleteGameAsync(string gameId)
        {
            var filter = Builders<GameDetails>.Filter.Eq(g => g.Id, gameId);
            await _gamesCollection.DeleteOneAsync(filter);
        }
    }
}
