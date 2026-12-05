using BuildingBlocks.Contracts;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using TransactionService.DTOs;
using TransactionService.Models;
using TransactionService.Repositories;
using TransactionService.Services;


namespace TransactionService.Controllers;

[ApiController]
[Route("api/[controller]")]          // => /api/transactions
public class TransactionsController : ControllerBase
{
    private readonly IRepository<TransactionEntity> _repo;
    private readonly IAccountClient _accounts;
    private readonly IPublishEndpoint _publisher;

    public TransactionsController(IRepository<TransactionEntity> repo, IAccountClient accounts, IPublishEndpoint publisher)
    {
        _repo = repo;
        _accounts = accounts;
        _publisher = publisher;
    }

    [HttpPost]
    public async Task<ActionResult<TransactionDto>> Create(CreateTransactionDto dto)
    {
        if (dto.CompteSourceId == dto.CompteDestId)
            return BadRequest("Le compte source et le compte destination doivent être différents");   // 400

        CompteDto? source, dest;
        try
        {
            // Appel synchrone n°1 : le compte source existe-t-il et le solde est-il suffisant ?
            source = await _accounts.GetCompteAsync(dto.CompteSourceId);
            // Appel synchrone n°2 : le compte destination existe-t-il ?
            dest = await _accounts.GetCompteAsync(dto.CompteDestId);
        }
        catch (ServiceIndisponibleException ex)
        {
            return Problem(statusCode: StatusCodes.Status503ServiceUnavailable,
                           title: "Service indisponible",
                           detail: ex.Message);                                                      // 503
        }

        if (source is null) return NotFound("Compte source introuvable");                           // 404
        if (dest is null) return NotFound("Compte destination introuvable");
        if (source.Solde < dto.Montant) return BadRequest("Solde insuffisant");                      // 400

        var t = new TransactionEntity
        {
            Id = Guid.NewGuid(),
            CompteSourceId = dto.CompteSourceId,
            CompteDestId = dto.CompteDestId,
            Montant = dto.Montant,
            Statut = StatutTransaction.EnAttente,
            DateCreation = DateTime.UtcNow
        };
        await _repo.AddAsync(t);
        await _repo.SaveChangesAsync();

        // Événement asynchrone : Fraud va évaluer le virement.
        // Le ClientId vient gratuitement de l'appel à Account (source.ClientId).
        await _publisher.Publish(new TransactionCreated(
            t.Id, t.CompteSourceId, t.CompteDestId, source.ClientId, t.Montant, t.DateCreation));

        // 202 Accepted : le résultat final (Approuvee / Bloquee) arrivera plus tard
        return AcceptedAtAction(nameof(Get), new { id = t.Id }, ToDto(t));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TransactionDto>> Get(Guid id)
    {
        var t = await _repo.GetByIdAsync(id);
        if (t is null) return NotFound();
        return Ok(ToDto(t));
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<TransactionDto>>> List(int page = 1, int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 10;

        var r = await _repo.GetPagedAsync(page, pageSize);
        return Ok(new PagedResult<TransactionDto>
        {
            Page = r.Page,
            PageSize = r.PageSize,
            TotalCount = r.TotalCount,
            Items = r.Items.OrderByDescending(t => t.DateCreation).Select(ToDto).ToList()
        });
    }

    private static TransactionDto ToDto(TransactionEntity t)
    {
        return new TransactionDto(
            t.Id,
            t.CompteSourceId,
            t.CompteDestId,
            t.Montant,
            t.Statut.ToString(), // Conversion enum -> string
            t.DateCreation,
            t.MotifBlocage
        );
    }
}
