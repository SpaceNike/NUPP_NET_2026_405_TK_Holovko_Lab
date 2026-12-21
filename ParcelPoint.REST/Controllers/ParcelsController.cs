using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ParcelPoint.Common.Models;
using ParcelPoint.Common.Services;
using ParcelPoint.REST.Models;
using Db = ParcelPoint.Infrastructure.Models;
using Roles = ParcelPoint.Infrastructure.Models.Roles;

namespace ParcelPoint.REST.Controllers;

[ApiController]
[Route("api/parcels")]
[Produces("application/json")]
public class ParcelsController : ControllerBase
{
    private readonly ICrudServiceAsync<Db.ParcelModel> _parcels;
    private readonly ICrudServiceAsync<Db.CustomerModel> _customers;
    private readonly ICrudServiceAsync<Db.PickupPointModel> _points;

    private readonly UserManager<Db.UserModel> _users;

    public ParcelsController(ICrudServiceAsync<Db.ParcelModel> parcels,
        ICrudServiceAsync<Db.CustomerModel> customers,
        ICrudServiceAsync<Db.PickupPointModel> points,
        UserManager<Db.UserModel> users)
    {
        _users = users;
        _parcels = parcels;
        _customers = customers;
        _points = points;
    }

    /// <summary>Список посилок з пагінацією (персонал).</summary>
    [Authorize(Roles = $"{Roles.Admin},{Roles.Operator},{Roles.Courier}")]
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ParcelModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<ParcelModel>>> GetAll([FromQuery] int page = 1, [FromQuery] int amount = 10)
    {
        if (page < 1 || amount < 1 || amount > 100)
            return BadRequest(new { error = "page >= 1, amount від 1 до 100" });
        return Ok((await _parcels.ReadAllAsync(page, amount)).Select(x => x.ToApi()));
    }

    /// <summary>Посилка за Id (персонал).</summary>
    [Authorize(Roles = $"{Roles.Admin},{Roles.Operator},{Roles.Courier}")]
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ParcelModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ParcelModel>> GetById(Guid id)
    {
        try { return Ok((await _parcels.ReadAsync(id)).ToApi()); }
        catch (KeyNotFoundException) { return NotFound(new { error = $"Посилку {id} не знайдено" }); }
    }

    /// <summary>Відстеження посилки за трек-номером (доступно всім без входу).</summary>
    [AllowAnonymous]
    [HttpGet("tracking/{trackingNumber}")]
    [ProducesResponseType(typeof(ParcelModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ParcelModel>> GetByTracking(string trackingNumber)
    {
        var parcel = (await _parcels.ReadAllAsync()).FirstOrDefault(p => p.TrackingNumber == trackingNumber);
        return parcel == null ? NotFound(new { error = $"Посилку {trackingNumber} не знайдено" }) : Ok(parcel.ToApi());
    }

    /// <summary>Реєстрація нової посилки (оператор, адміністратор).</summary>
    [Authorize(Roles = $"{Roles.Admin},{Roles.Operator}")]
    [HttpPost]
    [ProducesResponseType(typeof(ParcelModel), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ParcelModel>> Create(ParcelCreateModel model)
    {
        if (!await Exists(_customers, model.CustomerId))
            return BadRequest(new { error = $"Клієнта {model.CustomerId} не існує" });
        if (!await Exists(_points, model.PickupPointId))
            return BadRequest(new { error = $"Пункту видачі {model.PickupPointId} не існує" });

        var entity = new Db.ParcelModel
        {
            Id = Guid.NewGuid(), TrackingNumber = Parcel.GenerateTrackingNumber(), WeightKg = model.WeightKg,
            DeclaredValue = model.DeclaredValue, Status = ParcelStatus.Created, CreatedAt = DateTime.Now,
            CustomerId = model.CustomerId, PickupPointId = model.PickupPointId, CourierId = model.CourierId
        };
        await _parcels.CreateAsync(entity);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity.ToApi());
    }

    /// <summary>Зміна статусу посилки (кур'єр, оператор, адміністратор).</summary>
    [Authorize(Roles = $"{Roles.Admin},{Roles.Operator},{Roles.Courier}")]
    [HttpPatch("{id:guid}/status")]
    [ProducesResponseType(typeof(ParcelModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ParcelModel>> ChangeStatus(Guid id, ParcelStatusModel model)
    {
        Db.ParcelModel entity;
        try { entity = await _parcels.ReadAsync(id); }
        catch (KeyNotFoundException) { return NotFound(new { error = $"Посилку {id} не знайдено" }); }

        entity.Status = model.Status;
        await _parcels.UpdateAsync(entity);
        return Ok(entity.ToApi());
    }

    /// <summary>Видалення посилки (лише адміністратор).</summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _parcels.RemoveAsync(await _parcels.ReadAsync(id));
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { error = $"Посилку {id} не знайдено" });
        }
    }

    /// <summary>Мої посилки (клієнт бачить лише посилки, прив'язані до свого облікового запису).</summary>
    [Authorize(Roles = Roles.Customer)]
    [HttpGet("my")]
    [ProducesResponseType(typeof(IEnumerable<ParcelModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IEnumerable<ParcelModel>>> GetMy()
    {
        var user = await _users.GetUserAsync(User);
        if (user?.CustomerId == null) return Ok(Array.Empty<ParcelModel>());
        var mine = (await _parcels.ReadAllAsync()).Where(p => p.CustomerId == user.CustomerId).Select(p => p.ToApi());
        return Ok(mine);
    }

    private static async Task<bool> Exists<T>(ICrudServiceAsync<T> service, Guid id)
    {
        try { await service.ReadAsync(id); return true; }
        catch (KeyNotFoundException) { return false; }
    }
}
