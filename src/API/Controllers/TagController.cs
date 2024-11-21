using Microsoft.AspNetCore.Mvc;
using PlaylistManager.Data.Models;
using PlaylistManager.Data.Repositories;

namespace PlaylistManager.API.Controllers;

[Route("/api/tag")]
public class TagController(ITagRepository repo) : Controller
{
    [HttpGet("")]
    public async Task<IEnumerable<Tag>> Index()
    {
        return await repo.AllAsync();
    }

    [HttpGet("{id:long}")]
    [Produces(typeof(Tag))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(long id)
    {
        var result = await repo.ByIdAsync(id);
        if (result == null)
        {
            return NotFound();
        }

        return Json(result);
    }

    [HttpPost("")]
    [ProducesResponseType(typeof(Tag), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Create([FromBody] TagCreateRequest request)
    {
        if (request.Title == null)
        {
            return UnprocessableEntity("Required Field is null");
        }
        var result = await repo.CreateAsync(request);
        return Created($"/api/tag/{result.Id}", result);
    }

    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(long id, [FromBody] Tag body)
    {
        if (id <= 0)
        {
            return BadRequest("id is invalid");
        }
        if (body.Title == null)
        {
            return UnprocessableEntity("Required Field is null");
        }

        var request = body with { Id = id };
        await repo.UpdateAsync(request);
        return NoContent();
    }

    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(long id)
    {
        var result = await repo.DeleteAsync(id);

        if (result == null)
        {
            return NotFound();
        }

        return Json(result);
    }

}
