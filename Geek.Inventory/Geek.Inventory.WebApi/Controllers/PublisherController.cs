using Geek.Inventory.Data.Repositories;
using Geek.Inventory.WebApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Geek.Inventory.WebApi.Controllers;

/// <summary>
///     Publisher controller.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class PublisherController : ControllerBase
{
    private readonly IPublisherRepository _publisherRepository;

    public PublisherController(IPublisherRepository publisherRepository)
    {
        _publisherRepository = publisherRepository;
    }

    /// <summary>
    ///     Get all publishers.
    /// </summary>
    /// <returns>List of publishers</returns>
    [HttpGet("all")]
    [Authorize]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await _publisherRepository.GetAll();
        return Ok(result);
    }

    /// <summary>
    ///     Create new publisher
    /// </summary>
    /// <param name="publisher">Publisher</param>
    /// <returns></returns>
    [HttpPut]
    [Authorize]
    public async Task<IActionResult> InsertAsync([FromBody] PublisherDto publisher)
    {
        var result = await _publisherRepository.InsertAsync(publisher.CompanyName);
        return Ok(result);
    }
}