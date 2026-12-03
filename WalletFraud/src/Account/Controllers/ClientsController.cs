
using Account.DTOs;
using Account.Models;
using Account.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Account.Controllers;

[ApiController]
[Route("api/[controller]")]          // => /api/clients
public class ClientsController : ControllerBase
{
    private readonly IRepository<Client> _repo;
    public ClientsController(IRepository<Client> repo) => _repo = repo;

    [HttpPost]
    public async Task<ActionResult<ClientDto>> Create(CreateClientDto dto)
    {
        var client = new Client
        {
            Id = Guid.NewGuid(),
            UserId = dto.UserId,
            Nom = dto.Nom,
            Prenom = dto.Prenom,
            Email = dto.Email
        };
        await _repo.AddAsync(client);
        await _repo.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = client.Id }, ToDto(client));   // 201
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ClientDto>> Get(Guid id)
    {
        var client = await _repo.GetByIdAsync(id);
        if (client is null) return NotFound();                                          // 404
        return Ok(ToDto(client));                                                       // 200
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ClientDto>>> List(int page = 1, int pageSize = 10)
    {
        var r = await _repo.GetPagedAsync(page, pageSize);
        return Ok(new PagedResult<ClientDto>
        {
            Page = r.Page,
            PageSize = r.PageSize,
            TotalCount = r.TotalCount,
            Items = r.Items.Select(ToDto).ToList()
        });
    }

    private static ClientDto ToDto(Client c) => new(c.Id, c.Nom, c.Prenom, c.Email);
}