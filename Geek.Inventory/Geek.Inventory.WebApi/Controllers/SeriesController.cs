using Geek.Inventory.Data.Repositories;
using Geek.Inventory.WebApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Geek.Inventory.WebApi.Controllers;

/// <summary>
///     Series controller.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class SeriesController : ControllerBase
{
    private readonly ISeriesRepository _seriesRepository;

    public SeriesController(ISeriesRepository seriesRepository)
    {
        _seriesRepository = seriesRepository;
    }

    /// <summary>
    ///     Get all series.
    /// </summary>
    /// <returns>List of series</returns>
    [HttpGet("all")]
    [Authorize]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await _seriesRepository.GetAll();
        return Ok(result);
    }

    /// <summary>
    ///     Create new series
    /// </summary>
    /// <param name="series">Series</param>
    /// <returns></returns>
    [HttpPut]
    [Authorize]
    public async Task<IActionResult> InsertAsync([FromBody] SeriesDto series)
    {
        var result = await _seriesRepository.InsertAsync(series.SeriesName);
        return Ok(result);
    }
}