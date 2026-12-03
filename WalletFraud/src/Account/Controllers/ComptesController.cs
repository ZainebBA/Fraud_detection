
using Account.DTOs;
using Account.Models;
using Account.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Account.Controllers;

[ApiController]
[Route("api/[controller]")]          // => /api/comptes
public class ComptesController : ControllerBase
{
    private readonly IRepository<Compte> _comptes;
    private readonly IRepository<Client> _clients;

    public ComptesController(IRepository<Compte> comptes, IRepository<Client> clients)
    {
        _comptes = comptes;
        _clients = clients;
    }

    [HttpPost]
    public async Task<ActionResult<CompteDto>> Create(CreateCompteDto dto)
    {
        if (await _clients.GetByIdAsync(dto.ClientId) is null)
            return NotFound("Client introuvable");                                      // 404

        var compte = new Compte
        {
            Id = Guid.NewGuid(),
            Numero = Guid.NewGuid().ToString("N")[..10].ToUpper(),
            Solde = 0,
            ClientId = dto.ClientId
        };
        await _comptes.AddAsync(compte);
        await _comptes.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = compte.Id }, ToDto(compte));     // 201
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CompteDto>> Get(Guid id)
    {
        var c = await _comptes.GetByIdAsync(id);
        if (c is null) return NotFound();
        return Ok(ToDto(c));
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<CompteDto>>> List(int page = 1, int pageSize = 10)
    {
        var r = await _comptes.GetPagedAsync(page, pageSize);
        return Ok(new PagedResult<CompteDto>
        {
            Page = r.Page,
            PageSize = r.PageSize,
            TotalCount = r.TotalCount,
            Items = r.Items.Select(ToDto).ToList()
        });
    }

    [HttpPost("{id:guid}/depot")]
    public async Task<IActionResult> Depot(Guid id, MontantDto dto)
    {
        var c = await _comptes.GetByIdAsync(id);
        if (c is null) return NotFound();
        c.Solde += dto.Montant;
        await _comptes.SaveChangesAsync();
        return NoContent();                                                             // 204
    }

    [HttpPost("{id:guid}/retrait")]
    public async Task<IActionResult> Retrait(Guid id, MontantDto dto)
    {
        var c = await _comptes.GetByIdAsync(id);
        if (c is null) return NotFound();
        if (c.Solde < dto.Montant) return BadRequest("Solde insuffisant");              // 400
        c.Solde -= dto.Montant;
        await _comptes.SaveChangesAsync();
        return NoContent();
    }

    private static CompteDto ToDto(Compte c) => new(c.Id, c.Numero, c.Solde, c.ClientId);
}