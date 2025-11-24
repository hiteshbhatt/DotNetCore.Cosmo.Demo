using AzureCosmoDb.Demo.API.Repository.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AzureCosmoDb.Demo.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VenuesController : ControllerBase
    {
        private readonly IVenueRepository _venueRepository;
        public VenuesController(IVenueRepository venueRepository)
        {
            _venueRepository = venueRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllVenues()
        {
            var venues = await _venueRepository.GetAllAsync();
            return Ok(venues);
        }

        [HttpGet("{id}/{partitionKey}")]
        public async Task<IActionResult> GetVenueById(string id, string partitionKey)
        {
            var venue = await _venueRepository.GetByIdAsync(id, partitionKey);
            if (venue == null)
            {
                return NotFound();
            }
            return Ok(venue);
        }
        [HttpPost]
        public async Task<IActionResult> CreateVenue([FromBody] Models.Venue venue)
        {
            var createdVenue = await _venueRepository.AddAsync(venue);
            return CreatedAtAction(nameof(GetVenueById), new { id = createdVenue.Id, partitionKey = createdVenue.City }, createdVenue);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateVenue([FromBody] Models.Venue venue)
        {
           
            var existingVenue = await _venueRepository.GetByIdAsync(venue.Id, venue.City);
            if (existingVenue == null)
            {
                return NotFound();
            }
            var updatedVenue = await _venueRepository.UpdateAsync(venue);
            return Ok(updatedVenue);
        }

        [HttpDelete("{id}/{partitionKey}")]
        public async Task<IActionResult> DeleteVenue(string id, string partitionKey)
        {
            var existingVenue = await _venueRepository.GetByIdAsync(id, partitionKey);
            if (existingVenue == null)
            {
                return NotFound();
            }
            await _venueRepository.DeleteAsync(id, partitionKey);
            return NoContent();
        }

        [HttpGet("locality/{locality}")]
        public async Task<IActionResult> GetVenuesByLocality(string locality)
        {
            var venues = await _venueRepository.GetAllByLocalityAsync(locality);
            return Ok(venues);
        }

        [HttpPost("bulk-insert")]
        public async Task<IActionResult> BulkInsertVenues([FromBody] IEnumerable<Models.Venue> venues)
        {
            await _venueRepository.BulkInsert(venues);
            return Ok();
        }
    }
}
