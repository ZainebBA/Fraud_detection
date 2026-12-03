using AutoMapper;
using Fraud.Dtos;
using Fraud.Entities;
using Fraud.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Fraud.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReglesController : ControllerBase
    {
        private readonly IRepository<Regle> _repo;
        private readonly IMapper _mapper;

        public ReglesController(IRepository<Regle> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<RegleDto>>> List(int page = 1, int pageSize = 10)
        {
            var r = await _repo.GetPagedAsync(page, pageSize);
            return Ok(new PagedResult<RegleDto>
            {
                Page = r.Page,
                PageSize = r.PageSize,
                TotalCount = r.TotalCount,
                Items = _mapper.Map<List<RegleDto>>(r.Items)
            });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<RegleDto>> Get(Guid id)
        {
            var r = await _repo.GetByIdAsync(id);
            if (r is null) return NotFound();                       // 404
            return Ok(_mapper.Map<RegleDto>(r));
        }

        [HttpPost]
        public async Task<ActionResult<RegleDto>> Create(SaveRegleDto dto)
        {
            if (dto.Seuil <= 0) return BadRequest("Seuil invalide"); // 400

            var regle = _mapper.Map<Regle>(dto);
            regle.Id = Guid.NewGuid();

            await _repo.AddAsync(regle);
            await _repo.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = regle.Id },
                                   _mapper.Map<RegleDto>(regle));   // 201
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, SaveRegleDto dto)
        {
            var regle = await _repo.GetByIdAsync(id);
            if (regle is null) return NotFound();

            _mapper.Map(dto, regle);       // copie le DTO DANS l'entité existante
            await _repo.SaveChangesAsync();
            return NoContent();                                      // 204
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var regle = await _repo.GetByIdAsync(id);
            if (regle is null) return NotFound();

            _repo.Remove(regle);
            await _repo.SaveChangesAsync();
            return NoContent();
        }
    }
}
