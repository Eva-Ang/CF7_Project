using Geek.Inventory.Data.Repositories;
using Geek.Inventory.WebApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Geek.Inventory.WebApi.Controllers;

/// <summary>
///     Language controller.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class LanguageController : ControllerBase
{
    private readonly ILanguageRepository _languageRepository;

    public LanguageController(ILanguageRepository languageRepository)
    {
        _languageRepository = languageRepository;
    }

    /// <summary>
    ///     Get all languages.
    /// </summary>
    /// <returns>List of languages</returns>
    [HttpGet("all")]
    [Authorize]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await _languageRepository.GetAllAsync();
        return Ok(result);
    }

    /// <summary>
    ///     Create new language
    /// </summary>
    /// <param name="language">Language</param>
    /// <returns></returns>
    [HttpPut]
    [Authorize]
    public async Task<IActionResult> InsertAsync([FromBody] LanguageDto language)
    {
        var result = await _languageRepository.InsertAsync(language.LanguageName);
        return Ok(result);
    }
}