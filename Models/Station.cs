/**
 * Represents an EV charging station entity
 * Author: IT22341822
 */

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace EVStationAPI.Models
{
    /// Represents an electric vehicle charging station with details about
    /// location, capacity, availability, and operational status
    public class Station
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [Required(ErrorMessage = "Station name is required")]
        [BsonElement("name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Location is required")]
        [BsonElement("location")]
        public string Location { get; set; } = string.Empty;

        [Required(ErrorMessage = "Type is required")]
        [BsonElement("type")]
        public string Type { get; set; } = "AC";

        [Required(ErrorMessage = "Total slots is required")]
        [Range(1, 100)]
        [BsonElement("totalSlots")]
        public int TotalSlots { get; set; }

        [Required(ErrorMessage = "Available slots is required")]
        [Range(0, 100)]
        [BsonElement("availableSlots")]
        public int AvailableSlots { get; set; }

        [Required(ErrorMessage = "Schedule is required")]
        [BsonElement("schedule")]
        public string Schedule { get; set; } = string.Empty;

        [BsonElement("isActive")]
        public bool IsActive { get; set; } = true;

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [BsonElement("updatedAt")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}