using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParcelPoint.Common.Services;
using ParcelPoint.REST.Models;
using Db = ParcelPoint.Infrastructure.Models;
using Roles = ParcelPoint.Infrastructure.Models.Roles;

namespace ParcelPoint.REST.Controllers;

[ApiController]
[Route("api/pickup-points")]
[Produces("application/json")]
public class PickupPointsController : ControllerBase
{
    private readonly ICrudServiceAsync<Db.PickupPointModel> _service;

    public PickupPointsController(ICrudServiceAsync<Db.PickupPointModel> service)
    {
        _service = service;
    }

    /// <summary>Список пунктів видачі та поштоматів.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<PickupPointModel>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PickupPointModel>>> GetAll([FromQuery] string? city = null)
    {
        var items = await _service.ReadAllAsync();
        if (!string.IsNullOrWhiteSpace(city)) items = items.Where(p => p.City == city);
        return Ok(items.Select(x => x.ToApi()));
    }

    /// <summary>Пункт видачі за Id.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PickupPointModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PickupPointModel>> GetById(Guid id)
    {
        try { return Ok((await _service.ReadAsync(id)).ToApi()); }
        catch (KeyNotFoundException) { return NotFound(new { error = $"Пункт {id} не знайдено" }); }
    }

    /// <summary>Створення пункту видачі.</summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpPost]
    [ProducesResponseType(typeof(PickupPointModel), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PickupPointModel>> Create(PickupPointEditModel model)
    {
        if (model.OpenHour >= model.CloseHour)
            return BadRequest(new { error = "Година відкриття має бути меншою за годину закриття" });
        var entity = new Db.PickupPointModel
        {
            Id = Guid.NewGuid(), City = model.City, Address = model.Address, Capacity = model.Capacity,
            OpenHour = model.OpenHour, CloseHour = model.CloseHour
        };
        await _service.CreateAsync(entity);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity.ToApi());
    }

    /// <summary>Оновлення пункту видачі.</summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, PickupPointEditModel model)
    {
        if (model.OpenHour >= model.CloseHour)
            return BadRequest(new { error = "Година відкриття має бути меншою за годину закриття" });
        Db.PickupPointModel entity;
        try { entity = await _service.ReadAsync(id); }
        catch (KeyNotFoundException) { return NotFound(new { error = $"Пункт {id} не знайдено" }); }

        entity.City = model.City;
        entity.Address = model.Address;
        entity.Capacity = model.Capacity;
        entity.OpenHour = model.OpenHour;
        entity.CloseHour = model.CloseHour;
        await _service.UpdateAsync(entity);
        return NoContent();
    }

    /// <summary>Видалення пункту видачі (лише якщо в ньому немає посилок).</summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(Guid id)
    {
        Db.PickupPointModel entity;
        try { entity = await _service.ReadAsync(id); }
        catch (KeyNotFoundException) { return NotFound(new { error = $"Пункт {id} не знайдено" }); }

        try
        {
            await _service.RemoveAsync(entity);
            return NoContent();
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateException)
        {
            return Conflict(new { error = "У пункті є посилки, видалити його не можна" });
        }
    }
}
