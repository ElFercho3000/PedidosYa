using Aplication.DTos;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteController : ControllerBase
    {
        private readonly ICliente _cliente;
        private readonly IMapper _mapper;

        public ClienteController(ICliente cliente, IMapper mapper)
        {
            _cliente = cliente;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var clientes = await _cliente.All();
            if (!clientes.Any())
                return NotFound("No hay clientes");

            return Ok(_mapper.Map<IEnumerable<ClienteDTOs>>(clientes));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var cliente = await _cliente.ObtenerId(id);
            if (cliente == null)
                return NotFound("Cliente no encontrado");

            return Ok(_mapper.Map<ClienteDTOs>(cliente));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ClienteDTOs dto)
        {
            var cliente = _mapper.Map<Cliente>(dto);
            await _cliente.Crear(cliente);
            return Ok(dto);
        }
    }
}
