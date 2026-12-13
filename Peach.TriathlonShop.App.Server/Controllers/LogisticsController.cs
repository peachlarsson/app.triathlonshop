using Microsoft.AspNetCore.Mvc;
using Peach.TriathlonShop.Api.Client;
using Peach.TriathlonShop.Api.Contract.Models;
using Peach.TriathlonShop.Api.Contract.Models.Stock;
using Peach.TriathlonShop.Api.Contract.Models.Transport;

namespace Peach.TriathlonShop.App.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LogisticsController(ITriathlonShopClient triathlonShopClient) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<OrderResponseDto>>> GetPaginated([FromQuery] GetOrdersRequestDto request)
    {
        var response = await triathlonShopClient.GetOrdersAsync(request);

        if (response == null)
        {
            return StatusCode(StatusCodes.Status500InternalServerError);
        }

        if (!response.IsSuccess)
        {
            return StatusCode(response.StatusCode, response.ErrorMessage);
        }

        if (response.Content == null)
        {
            return StatusCode(StatusCodes.Status500InternalServerError);
        }

        var result = new PaginatedResponse<OrderResponseDto>
        {
            Data = response.Content.Data,
            TotalPrice = response.Content.TotalPrice,
            TotalCount = response.Content.TotalCount,
            PageNumber = response.Content.PageNumber,
            PageSize = response.Content.PageSize
        };

        return Ok(result);
    }

    [HttpGet("warehouses")]
    public async Task<ActionResult<GetAllWarehouseStockDto>> GetAllWarehouseStockAsync()
    {
        var response = await triathlonShopClient.GetStockWarehousesAsync();

        if (response.IsSuccess)
        {
            return Ok(response.Content ?? new GetAllWarehouseStockDto());
        }

        return StatusCode(response.StatusCode, response.ErrorMessage);
    }


    [HttpGet("flight-track")]
    public async Task<ActionResult<FlightTrackResponse>> GetFlightTrackAsync()
    {
        var response = await triathlonShopClient.GetFlightTrackAsync();

        if (response.IsSuccess)
        {
            return Ok(response.Content ?? new FlightTrackResponse());
        }

        return StatusCode(response.StatusCode, response.ErrorMessage);
    }
}
