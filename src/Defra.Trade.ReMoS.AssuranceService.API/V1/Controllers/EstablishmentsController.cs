using Defra.Trade.Address.V1.ApiClient.Model;
using Defra.Trade.ReMoS.AssuranceService.API.Core.Helpers;
using Defra.Trade.ReMoS.AssuranceService.API.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Reflection.Metadata;

namespace Defra.Trade.ReMoS.AssuranceService.API.V1.Controllers;

/// <summary>
/// class for establishments
/// </summary>
/// <remarks>
/// provides api endpoints for establishments
/// </remarks>
/// <param name="establishmentsService"></param>
/// <param name="logger"></param>
/// <exception cref="ArgumentNullException"></exception>
[ApiVersion("1")]
[ApiController]
[Produces("application/json")]
[Route("[controller]")]
public class EstablishmentsController(IEstablishmentsService establishmentsService, ILogger<EstablishmentsController> logger) : ControllerBase
{
    private readonly IEstablishmentsService _establishmentsService = establishmentsService ?? throw new ArgumentNullException(nameof(establishmentsService));

    /// <summary>
    /// Get a location using Id
    /// </summary>
    /// <param name="id"></param>
    /// <returns>LogisticsLocationDTO</returns>
    [HttpGet("{id}", Name = "GetLogisticsLocationByIdAsync")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LogisticsLocationDto))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetLogisticsLocationByIdAsync(Guid id)
    {
        const string message = $"Entered {nameof(EstablishmentsController)}.{nameof(GetLogisticsLocationByIdAsync)}";
        logger.LogInformation(message);

        LogisticsLocationDto? result;
        try
        {
            result = await _establishmentsService.GetLogisticsLocationByIdAsync(id);
            if (result == null)
            {
                return NotFound("Establishment not found");
            }
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
        return Ok(result);
    }

    /// <summary>
    /// Get all locations in a post code
    /// </summary>
    /// <param name="postcode"></param>
    /// <returns>List of logistic locations</returns>
    [HttpGet("Postcode/{postcode}", Name = "GetLogisticsLocationsByPostcodeAsync")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<LogisticsLocationDto>))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetLogisticsLocationsByPostcodeAsync(string postcode)
    {
        logger.LogInformation("Entered {Class}.{Method}", nameof(EstablishmentsController), nameof(GetLogisticsLocationsByPostcodeAsync));
        IEnumerable<LogisticsLocationDto>? result;
        try
        {
            result = await _establishmentsService.GetLogisticsLocationsByPostcodeAsync(postcode);
            if (result == null || result.ToList().Count < 1)
            {
                return NotFound("No establishments found");
            }
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
        return Ok(result);
    }

    /// <summary>
    /// Get all locations belonging to the trade party
    /// </summary>
    /// <param name="tradePartyId"></param>
    /// <param name="includeRejected"></param>
    /// <param name="searchTerm"></param>
    /// <param name="sortColumn"></param>
    /// <param name="sortDirection"></param>
    /// <param name="NI_GBFlag"></param>
    /// <param name="pageNumber"></param>
    /// <param name="pageSize"></param>
    /// <returns>IEnumerable of LogisticLocationDTO</returns>
    [HttpGet("Party/{tradePartyId}", Name = "GetLogisticsLocationsForTradePartyAsync")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<LogisticsLocationDto>))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetLogisticsLocationsForTradePartyAsync(
        Guid tradePartyId,
        [FromQuery(Name = "includeRejected")] bool includeRejected,
        [FromQuery(Name = "searchTerm")] string? searchTerm,
        [FromQuery(Name = "sortColumn")] string? sortColumn,
        [FromQuery(Name = "sortDirection")] string? sortDirection,
        [FromQuery(Name = "ni_gbFlag")] string? NI_GBFlag,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 50)
    {
        const int maxPageSize = 50;
        pageSize = (pageSize > maxPageSize) ? maxPageSize : pageSize;

        logger.LogInformation("Entered {Class}.{Method}", nameof(EstablishmentsController), nameof(GetLogisticsLocationsForTradePartyAsync));

        PagedList<LogisticsLocationDto>? result;

        try
        {
            if (includeRejected) result = await _establishmentsService.GetAllLogisticsLocationsForTradePartyAsync(tradePartyId, NI_GBFlag, searchTerm, sortColumn, sortDirection, pageNumber, pageSize);
            else result = await _establishmentsService.GetActiveLogisticsLocationsForTradePartyAsync(tradePartyId, NI_GBFlag, searchTerm, sortColumn, sortDirection, pageNumber, pageSize);

            if (result == null)
            {
                return NotFound("No trade party found");
            }
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }

        return Ok(result);
    }

    /// <summary>
    /// Get all locations
    /// </summary>
    /// <returns>List of logistic locations</returns>
    [HttpGet(Name = "GetAllLogisticsLocationsAsync")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<LogisticsLocationDto>))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetAllLogisticsLocationsAsync()
    {
        logger.LogInformation("Entered {Class}.{Method}", nameof(EstablishmentsController), nameof(GetAllLogisticsLocationsAsync));

        IEnumerable<LogisticsLocationDto>? result;
        try
        {
            result = await _establishmentsService.GetAllLogisticsLocationsAsync();
            if (result == null || result.ToList().Count < 1)
            {
                return NotFound("No establishments found");
            }
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
        return Ok(result);
    }

    /// <summary>
    /// Add a location to a trade party
    /// </summary>
    /// <param name="tradePartyId"></param>
    /// <param name="dto"></param>
    /// <returns>logistic location id</returns>
    [HttpPost("Party/{tradePartyId}")]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(Guid))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    public async Task<IActionResult> AddLogisticsLocationToTradePartyAsync(Guid tradePartyId, LogisticsLocationDto dto)
    {
        logger.LogInformation("Entered {Class}.{Method}", nameof(EstablishmentsController), nameof(AddLogisticsLocationToTradePartyAsync));

        LogisticsLocationDto? createdLocation;

        try
        {
            if (await _establishmentsService.EstablishmentAlreadyExists(dto, tradePartyId))
            {
                return BadRequest("Establishment already exists");
            }

            createdLocation = await _establishmentsService.AddLogisticsLocationAsync(tradePartyId, dto);

            if (createdLocation != null)
            {
                return CreatedAtRoute("GetLogisticsLocationByIdAsync", new { id = createdLocation.Id }, createdLocation.Id);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in {Class}.{Method}", nameof(EstablishmentsController), nameof(AddLogisticsLocationToTradePartyAsync));
            return BadRequest(ex.Message);
        }
        return BadRequest("No establishment added");
    }

    /// <summary>
    /// Updates logistics location
    /// </summary>
    /// <param name="id"></param>
    /// <param name="request"></param>
    /// <returns>No content</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> UpdateLogisticsLocationAsync(Guid id, LogisticsLocationDto request)
    {
        logger.LogInformation("Entered {Class}.{Method}", nameof(EstablishmentsController), nameof(UpdateLogisticsLocationAsync));

        LogisticsLocationDto? establishmentDto;
        try
        {
            if (!request.IsRemoved && await _establishmentsService.EstablishmentAlreadyExists(request, request.TradePartyId!.Value))
            {
                return BadRequest("Establishment already exists");
            }

            establishmentDto = await _establishmentsService.UpdateLogisticsLocationAsync(id, request);
            if (establishmentDto == null)
            {
                return NotFound("No establishments found");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in {Class}.{Method}", nameof(EstablishmentsController), nameof(UpdateLogisticsLocationAsync));
            return BadRequest(ex.Message);
        }
        return NoContent();
    }

    /// <summary>
    /// Deletes a location with a given id
    /// </summary>
    /// <param name="id"></param>
    /// <returns>No content</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<ActionResult> RemoveEstablishmentAsync(Guid id)
    {
        logger.LogInformation("Entered {Class}.{Method}", nameof(EstablishmentsController), nameof(RemoveEstablishmentAsync));

        try
        {
            if (!await _establishmentsService.RemoveLogisticsLocationAsync(id))
            {
                return NotFound("No establishments found");
            }
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
        return NoContent();
    }

    /// <summary>
    /// Get Trade.Address addresses by postcode
    /// </summary>
    /// <param name="postcode"></param>
    /// <returns></returns>
    [HttpGet("Trade/Postcode/{postcode}", Name = "GetTradeAddressApiLocations")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<AddressDto>))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public IActionResult GetTradeAddressApiLocations(string postcode)
    {
        logger.LogInformation("Entered {Class}.{Method}", nameof(EstablishmentsController), nameof(GetTradeAddressApiLocations));

        List<AddressDto> result;
        try
        {
            result = _establishmentsService.GetTradeAddressApiByPostcode(postcode);

            if (result == null)
                return NotFound("No establishments found");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
        return Ok(result);
    }

    /// <summary>
    /// Get a logistics location by UPRN
    /// </summary>
    /// <param name="uprn"></param>
    /// <returns></returns>
    [HttpGet("Trade/Uprn/{uprn}", Name = "GetLogisticsLocationByUprn")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LogisticsLocationDto))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public IActionResult GetLogisticsLocationByUprn(string uprn)
    {
        logger.LogInformation("Entered {Class}.{Method}", nameof(EstablishmentsController), nameof(GetLogisticsLocationByUprn));

        LogisticsLocationDto? result;
        try
        {
            result = _establishmentsService.GetLogisticsLocationByUprnAsync(uprn);

            if (result == null)
            {
                return NotFound("No establishments found");
            }
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
        return Ok(result);
    }

    /// <summary>
    /// Updates logistics location
    /// </summary>
    /// <param name="id"></param>
    /// <param name="request"></param>
    /// <returns>No content</returns>
    [HttpPut("SelfServe/{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> UpdateLogisticsLocationSelfServeAsync(Guid id, LogisticsLocationDto request)
    {
        logger.LogInformation("Entered {Class}.{Method}", nameof(EstablishmentsController), nameof(UpdateLogisticsLocationSelfServeAsync));

        LogisticsLocationDto? establishmentDto;
        try
        {
            if (!request.IsRemoved && await _establishmentsService.EstablishmentAlreadyExists(request, request.TradePartyId!.Value))
            {
                return BadRequest("Establishment already exists");
            }

            establishmentDto = await _establishmentsService.UpdateLogisticsLocationSelfServeAsync(id, request);
            if (establishmentDto == null)
            {
                return NotFound("No establishments found");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in {Class}.{Method}", nameof(EstablishmentsController), nameof(UpdateLogisticsLocationSelfServeAsync));
            return BadRequest(ex.Message);
        }
        return NoContent();
    }
}