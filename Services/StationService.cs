/**
 * Implements business logic for station operations
 * Author: IT22341822
 */

using EVStationAPI.Models;
using EVStationAPI.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace EVStationAPI.Services
{
    public class StationService : IStationService
    {
        private readonly IMongoCollection<Station> _stationsCollection;

        public StationService(IOptions<MongoDBSettings> mongoDBSettings)
        {
            var mongoClient = new MongoClient(mongoDBSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDBSettings.Value.DatabaseName);
            _stationsCollection = mongoDatabase.GetCollection<Station>(mongoDBSettings.Value.CollectionName);
        }

        public async Task<List<Station>> GetAllAsync()
        {
            // Retrieves all stations from MongoDB collection
            return await _stationsCollection.Find(_ => true).ToListAsync();
        }

        public async Task<Station?> GetByIdAsync(string id)
        {
            // Finds a single station by its unique identifier
            return await _stationsCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
        }

        public async Task<Station> CreateAsync(Station station)
        {
            // Creates a new station with timestamps and inserts into MongoDB
            station.CreatedAt = DateTime.UtcNow;
            station.UpdatedAt = DateTime.UtcNow;
            await _stationsCollection.InsertOneAsync(station);
            return station;
        }

        public async Task<bool> UpdateAsync(string id, Station station)
        {
            // Updates an existing station and sets the updated timestamp
            station.UpdatedAt = DateTime.UtcNow;
            var result = await _stationsCollection.ReplaceOneAsync(x => x.Id == id, station);
            return result.IsAcknowledged && result.ModifiedCount > 0;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            // Deletes a station by its ID from MongoDB
            var result = await _stationsCollection.DeleteOneAsync(x => x.Id == id);
            return result.IsAcknowledged && result.DeletedCount > 0;
        }

        public async Task<bool> ToggleStatusAsync(string id)
        {
            // Toggles the active status of a station (active/inactive)
            var station = await GetByIdAsync(id);
            if (station == null) return false;

            station.IsActive = !station.IsActive;
            station.UpdatedAt = DateTime.UtcNow;

            var result = await _stationsCollection.ReplaceOneAsync(x => x.Id == id, station);
            return result.IsAcknowledged && result.ModifiedCount > 0;
        }
    }
}