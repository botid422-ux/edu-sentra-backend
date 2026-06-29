using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Common.Responses;
using SchoolManagement.Modules.v1.ReferenceData.Models.Dtos;
using SchoolManagement.Modules.v1.ReferenceData.Services;

namespace SchoolManagement.Modules.v1.ReferenceData.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/location")]
    [ApiController]
    public class LocationController : ControllerBase
    {
        private readonly LocationService _locationService;

        public LocationController(LocationService locationService)
        {
            _locationService = locationService;
        }

        /// <summary>
        /// Retrieves a list of available countries for selection or display.
        /// </summary>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An HTTP 200 response containing a list of country items. The list will be empty if no countries are
        /// available.</returns>
        [HttpGet("countries")]
        [Produces("application/json")]      
        [ProducesResponseType(typeof(List<CountryListItemDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<CountryListItemDto>>> GetCountries(CancellationToken cancellationToken)
        {
            var countries = await _locationService.GetCountriesAsync(cancellationToken);
            return Ok(countries);
        }

        /// <summary>
        /// Retrieves a list of states associated with the specified country.
        /// </summary>
        /// <param name="countryId">The unique identifier of the country for which to retrieve states. Cannot be null, empty, or whitespace.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An HTTP 200 response containing a list of state items if the country ID is valid; otherwise, an HTTP 400
        /// response if the country ID is invalid.</returns>
        [HttpGet("countries/{countryId}/states")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(List<StateListItemDto>), StatusCodes.Status200OK)]    
        public async Task<ActionResult<List<StateListItemDto>>> GetStatesByCountry(string countryId, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(countryId))
            {
                return BadRequest("Country id is required.");
            }

            var states = await _locationService.GetStatesByCountryIdAsync(countryId, cancellationToken);
            return Ok(states);
        }

        /// <summary>
        /// Retrieves a list of cities associated with the specified state. 
        /// </summary>
        /// <param name="stateId">The unique identifier of the state for which to retrieve cities. Cannot be null, empty, or whitespace.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An HTTP 200 response containing a list of city items if the state ID is valid; otherwise, an HTTP 400
        /// response if the state ID is missing or invalid.</returns>
        [HttpGet("states/{stateId}/cities")]
        [Produces("application/json")]  
        [ProducesResponseType(typeof(List<CityListItemDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<CityListItemDto>>> GetCitiesByState(string stateId, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(stateId))
            {
                return BadRequest("State id is required.");
            }

            var cities = await _locationService.GetCitiesByStateIdAsync(stateId, cancellationToken);
            return Ok(cities);
        }
    }
}
