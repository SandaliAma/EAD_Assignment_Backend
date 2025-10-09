/**
 * Handles HTTP requests for station operations
 * Author: IT22341822
 */

using EVStationAPI.Models;
using EVStationAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace EVStationAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StationsController : ControllerBase
    {
        private readonly IStationService _stationService;
        private readonly ILogger<StationsController> _logger;

        public StationsController(IStationService stationService, ILogger<StationsController> logger)
        {
            _stationService = stationService;
            _logger = logger;
        }

        // GET: api/stations
        [HttpGet]
        public async Task<ActionResult<List<Station>>> GetAll()
        {
            // Retrieves all stations from the database
            try
            {
                var stations = await _stationService.GetAllAsync();
                return Ok(stations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving stations");
                return StatusCode(500, "Internal server error");
            }
        }

        // GET: api/stations/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Station>> GetById(string id)
        {
            // Retrieves a specific station by its unique identifier
            try
            {
                var station = await _stationService.GetByIdAsync(id);
                if (station == null)
                {
                    return NotFound($"Station with ID {id} not found");
                }
                return Ok(station);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving station");
                return StatusCode(500, "Internal server error");
            }
        }

        // POST: api/stations
        [HttpPost]
        public async Task<ActionResult<Station>> Create([FromBody] Station station)
        {
            try
            {
                // Creates a new station with validation for available slots
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (station.AvailableSlots > station.TotalSlots)
                {
                    return BadRequest("Available slots cannot exceed total slots");
                }

                var createdStation = await _stationService.CreateAsync(station);
                return CreatedAtAction(nameof(GetById), new { id = createdStation.Id }, createdStation);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating station");
                return StatusCode(500, "Internal server error");
            }
        }

        // PUT: api/stations/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] Station station)
        {
            // Updates an existing station with validation and existence checks
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (station.AvailableSlots > station.TotalSlots)
                {
                    return BadRequest("Available slots cannot exceed total slots");
                }

                var existingStation = await _stationService.GetByIdAsync(id);
                if (existingStation == null)
                {
                    return NotFound($"Station with ID {id} not found");
                }

                station.Id = id;
                var success = await _stationService.UpdateAsync(id, station);

                if (success)
                {
                    return Ok(new { message = "Station updated successfully" });
                }

                return BadRequest("Failed to update station");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating station");
                return StatusCode(500, "Internal server error");
            }
        }

        // DELETE: api/stations/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            // Deletes a station by its ID after checking existence
            try
            {
                var existingStation = await _stationService.GetByIdAsync(id);
                if (existingStation == null)
                {
                    return NotFound($"Station with ID {id} not found");
                }

                var success = await _stationService.DeleteAsync(id);

                if (success)
                {
                    return Ok(new { message = "Station deleted successfully" });
                }

                return BadRequest("Failed to delete station");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting station");
                return StatusCode(500, "Internal server error");
            }
        }

        // PATCH: api/stations/{id}/toggle-status
        [HttpPatch("{id}/toggle-status")]
        public async Task<ActionResult> ToggleStatus(string id)
        {
            try
            {
                // Toggles the operational status of a station (active/inactive)
                var success = await _stationService.ToggleStatusAsync(id);

                if (success)
                {
                    return Ok(new { message = "Station status toggled successfully" });
                }

                return NotFound($"Station with ID {id} not found");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling status");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}