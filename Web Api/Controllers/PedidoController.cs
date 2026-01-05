using Aplication.DTos;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidoController : ControllerBase
    {
        private readonly IPedido _pedido;
        private readonly IMapper _mapper;

        public PedidoController(IPedido pedido, IMapper mapper)
        {
            _pedido = pedido;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _pedido.All();
            return Ok(_mapper.Map<IEnumerable<PedidoDTOs>>(data));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var ped = await _pedido.ObtenerId(id);
            if (ped == null)
                return NotFound();

            return Ok(_mapper.Map<PedidoDTOs>(ped));
        }

        [HttpPost]
        public async Task<IActionResult> Create(PedidoDTOs dto)
        {
            var entity = _mapper.Map<Pedido>(dto);
            await _pedido.Crear(entity);
            return Ok(dto);
        }

        [HttpPatch("{id}/estado")]
        public async Task<IActionResult> CambiarEstado(Guid id, string estado)
        {
            await _pedido.CambiarEstado(id, estado);
            return Ok();
        }
    }
}
