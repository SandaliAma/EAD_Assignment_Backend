/**
 * Defines contract for station operations
 * Author: IT22341822
 */

using EVStationAPI.Models;

namespace EVStationAPI.Services
{
    public interface IStationService
    {
        Task<List<Station>> GetAllAsync();
        Task<Station?> GetByIdAsync(string id);
        Task<Station> CreateAsync(Station station);
        Task<bool> UpdateAsync(string id, Station station);
        Task<bool> DeleteAsync(string id);
        Task<bool> ToggleStatusAsync(string id);
    }
}