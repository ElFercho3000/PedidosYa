using Aplication.DTos;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RepartidorController : ControllerBase
    {
        private readonly IRepartidor _repo;
        private readonly IMapper _mapper;

        public RepartidorController(IRepartidor repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        // ⭐ GET TODOS DISPONIBLES
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _repo.Disponibles();
            return Ok(_mapper.Map<IEnumerable<RepartidorDTOs>>(data));
        }

        // ⭐ GET POR ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var repartidor = await _repo.ObtenerId(id);

            if (repartidor == null)
                return NotFound("Repartidor no encontrado");

            return Ok(_mapper.Map<RepartidorDTOs>(repartidor));
        }

        // ⭐ POST — CREAR REPARTIDOR
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RepartidorDTOs dto)
        {
            var entity = _mapper.Map<Repartidor>(dto);

            await _repo.Crear(entity);

            return Ok(entity);
        }

        // ⭐ PATCH — CAMBIAR DISPONIBILIDAD
        [HttpPatch("{id}/estado")]
        public async Task<IActionResult> CambiarDisponible(Guid id, bool disponible)
        {
            await _repo.MarcarDisponible(id, disponible);
            return Ok();
        }
    }
}
