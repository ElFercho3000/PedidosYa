using Aplication.DTos;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidoDetalleController : ControllerBase
    {
        private readonly IPedidoDetalle _repo;
        private readonly IMapper _mapper;

        public PedidoDetalleController(IPedidoDetalle repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _repo.All();
            return Ok(_mapper.Map<IEnumerable<PedidoDetalleDTOs>>(data));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var detalle = await _repo.ObtenerId(id);

            if (detalle == null)
                return NotFound("Detalle no encontrado");

            return Ok(_mapper.Map<PedidoDetalleDTOs>(detalle));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PedidoDetalleDTOs dto)
        {
            var entity = _mapper.Map<PedidoDetalle>(dto);
            await _repo.Crear(entity);
            return Ok(dto);
        }
    }
}
