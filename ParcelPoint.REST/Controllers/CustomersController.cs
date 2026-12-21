using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParcelPoint.Common.Services;
using ParcelPoint.REST.Models;
using Db = ParcelPoint.Infrastructure.Models;
using Roles = ParcelPoint.Infrastructure.Models.Roles;

namespace ParcelPoint.REST.Controllers;

[ApiController]
[Route("api/customers")]
[Authorize(Roles = $"{Roles.Admin},{Roles.Operator}")]
[Produces("application/json")]
public class CustomersController : ControllerBase
{
    private readonly ICrudServiceAsync<Db.CustomerModel> _service;

    public CustomersController(ICrudServiceAsync<Db.CustomerModel> service)
    {
        _service = service;
    }

    /// <summary>Список клієнтів з пагінацією.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<CustomerModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<CustomerModel>>> GetAll([FromQuery] int page = 1, [FromQuery] int amount = 10)
    {
        if (page < 1 || amount < 1 || amount > 100)
            return BadRequest(new { error = "page >= 1, amount від 1 до 100" });
        var items = await _service.ReadAllAsync(page, amount);
        return Ok(items.Select(x => x.ToApi()));
    }

    /// <summary>Клієнт за Id.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(CustomerModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CustomerModel>> GetById(Guid id)
    {
        try
        {
            return Ok((await _service.ReadAsync(id)).ToApi());
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { error = $"Клієнта {id} не знайдено" });
        }
    }

    /// <summary>Створення клієнта.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(CustomerModel), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CustomerModel>> Create(CustomerCreateModel model)
    {
        var entity = new Db.CustomerModel
        {
            Id = Guid.NewGuid(), FullName = model.FullName, Phone = model.Phone, Email = model.Email,
            BirthDate = model.BirthDate, RegisteredAt = DateTime.Now
        };
        await _service.CreateAsync(entity);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity.ToApi());
    }

    /// <summary>Оновлення клієнта.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, CustomerUpdateModel model)
    {
        Db.CustomerModel entity;
        try { entity = await _service.ReadAsync(id); }
        catch (KeyNotFoundException) { return NotFound(new { error = $"Клієнта {id} не знайдено" }); }

        entity.FullName = model.FullName;
        entity.Phone = model.Phone;
        entity.Email = model.Email;
        entity.LoyaltyPoints = model.LoyaltyPoints;
        await _service.UpdateAsync(entity);
        return NoContent();
    }

    /// <summary>Видалення клієнта разом з його посилками (лише адміністратор).</summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            var entity = await _service.ReadAsync(id);
            await _service.RemoveAsync(entity);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { error = $"Клієнта {id} не знайдено" });
        }
    }
}
