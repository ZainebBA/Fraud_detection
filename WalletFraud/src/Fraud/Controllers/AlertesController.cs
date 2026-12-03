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
    public class AlertesController : ControllerBase
    {
        private readonly IRepository<Alerte> _repo;
        private readonly IMapper _mapper;

        public AlertesController(IRepository<Alerte> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<AlerteDto>>> List(int page = 1, int pageSize = 10)
        {
            var r = await _repo.GetPagedAsync(page, pageSize);
            return Ok(new PagedResult<AlerteDto>
            {
                Page = r.Page,
                PageSize = r.PageSize,
                TotalCount = r.TotalCount,
                Items = _mapper.Map<List<AlerteDto>>(r.Items)
            });
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Traiter(Guid id, TraiterAlerteDto dto)
        {
            var alerte = await _repo.GetByIdAsync(id);
            if (alerte is null) return NotFound();

            _mapper.Map(dto, alerte);
            await _repo.SaveChangesAsync();
            return NoContent();
        }
    }
}
