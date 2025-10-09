/**
 * Defines contract for station operations
 * Author: IT22341822
 */

using EVStationAPI.Models;

namespace EVStationAPI.Services
{
    public interface IStationService
    {
        /// Retrieves all stations from the database
        Task<List<Station>> GetAllAsync();

        /// Retrieves a specific station by its unique identifier
        Task<Station?> GetByIdAsync(string id);

        /// Creates a new station in the database
        Task<Station> CreateAsync(Station station);

        /// Updates an existing station
        Task<bool> UpdateAsync(string id, Station station);

        /// Deletes a station from the database
        Task<bool> DeleteAsync(string id);

        /// Toggles the active status of a station
        Task<bool> ToggleStatusAsync(string id);
    }
}