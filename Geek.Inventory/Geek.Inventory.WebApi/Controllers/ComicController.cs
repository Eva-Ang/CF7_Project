using Geek.Inventory.Data.Models;
using Geek.Inventory.Data.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Geek.Inventory.WebApi.Controllers;

/// <summary>
///     Comic book controller.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ComicController : ControllerBase
{
    private readonly IComicRepository _comicRepository;
    private readonly ILanguageRepository _languageRepository;
    private readonly IPersonRepository _personRepository;
    private readonly ISeriesRepository _seriesRepository;
    private readonly IPublisherRepository _publisherRepository;

    public ComicController(
        IComicRepository comicRepository, 
        ILanguageRepository languageRepository, 
        IPersonRepository personRepository, 
        ISeriesRepository seriesRepository, 
        IPublisherRepository publisherRepository)
    {
        _comicRepository = comicRepository;
        _languageRepository = languageRepository;
        _personRepository = personRepository;
        _seriesRepository = seriesRepository;
        _publisherRepository = publisherRepository;
    }

    /// <summary>
    ///     Get all comic book entries.
    /// </summary>
    /// <returns>List of comics</returns>
    [HttpGet("all")]
    [Authorize]
    public async Task<IActionResult> GetAllComics()
    {
        var result = await _comicRepository.GetAllAsync();
        return Ok(result);
    }

    /// <summary>
    /// Update comic entry.
    /// </summary>
    /// <param name="id">Comic id</param>
    /// <param name="comicModel">Comic DTO</param>
    /// <returns></returns>
    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<IActionResult> UpdateComic(int id, [FromBody] ComicModel comicModel)
    {
        if (id != comicModel.Id) // Optional: ensure route id matches body id
            return BadRequest("Id mismatch.");

        var authorName = comicModel.Author.Split(" ");
        var author = await _personRepository.GetPersonByName(authorName[0], authorName[1]);
        if (author == null)
        {
            return BadRequest("Person not found.");
        }
        
        var language = await _languageRepository.GetLanguageByName(comicModel.LanguageName);
        var publisher = await _publisherRepository.GetPublisherByCompanyName(comicModel.Publisher);
        var series = await _seriesRepository.GetSeriesBySeriesName(comicModel.Series);

        var result = await _comicRepository.UpdateAsync(
            id,
            comicModel.SeriesNumber,
            comicModel.GreekTitle,
            comicModel.OriginalTitle,
            comicModel.Year,
            comicModel.PartNumber,
            comicModel.Comments,
            series?.Id,
            publisher?.Id,
            author.Id,
            language?.Id
        );
        
        return Ok(comicModel);
    }

    /// <summary>
    /// Insert a new comic.
    /// </summary>
    /// <param name="comicModel">Comic</param>
    /// <returns></returns>
    [HttpPut]
    [Authorize]
    public async Task<IActionResult> InsertAsync([FromBody] ComicModel comicModel)
    {
        var authorName = comicModel.Author.Split(" ");
        var author = await _personRepository.GetPersonByName(authorName[0], authorName[1]);
        if (author == null)
        {
            return BadRequest("Person not found.");
        }
        
        var language = await _languageRepository.GetLanguageByName(comicModel.LanguageName);
        var publisher = await _publisherRepository.GetPublisherByCompanyName(comicModel.Publisher);
        var series = await _seriesRepository.GetSeriesBySeriesName(comicModel.Series);

        var result = await _comicRepository.InsertAsync(
            comicModel.SeriesNumber,
            comicModel.GreekTitle,
            comicModel.OriginalTitle,
            comicModel.Year,
            comicModel.PartNumber,
            comicModel.Comments,
            series?.Id,
            publisher?.Id,
            author.Id,
            language?.Id
        );
        
        return Ok(comicModel);
    }

    /// <summary>
    ///     Delete a comic book.
    /// </summary>
    /// <param name="id">Comic book id</param>
    /// <returns></returns>
    [HttpDelete("{id:int}")]
    [Authorize]
    public async Task<IActionResult> DeleteComicById(int id)
    {
        var result = await _comicRepository.DeleteAsync(id);
        return Ok(result);
    }
}