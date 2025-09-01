using Geek.Inventory.Data.Repositories;
using Geek.Inventory.WebApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Geek.Inventory.WebApi.Controllers;

/// <summary>
///     Author controller.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthorController : ControllerBase
{
    private readonly IPersonRepository _personRepository;

    public AuthorController(IPersonRepository personRepository)
    {
        _personRepository = personRepository;
    }

    /// <summary>
    ///     Get all authors.
    /// </summary>
    /// <returns>List of authors</returns>
    [HttpGet("all")]
    [Authorize]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await _personRepository.GetAll();
        return Ok(result);
    }

    /// <summary>
    ///     Create new author
    /// </summary>
    /// <param name="author">Author</param>
    /// <returns></returns>
    [HttpPut]
    [Authorize]
    public async Task<IActionResult> InsertAsync([FromBody] AuthorDto author)
    {
        var result = await _personRepository.InsertAsync(author.FirstName, author.LastName);
        return Ok(result);
    }
}