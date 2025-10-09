/**
 * MongoDB Configuration Settings
 * Author: IT22341822
 */

namespace EVStationAPI.Settings
{
    /// Stores database connection parameters for the application
    public class MongoDBSettings
    {
        public string ConnectionString { get; set; } = string.Empty;
        public string DatabaseName { get; set; } = string.Empty;
        public string CollectionName { get; set; } = string.Empty;
    }
}