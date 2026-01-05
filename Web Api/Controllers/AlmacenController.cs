using Aplication.DTos;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlmacenController : ControllerBase
    {
        private readonly IAlmacen _almacen;
        private readonly IMapper _mapper;

        public AlmacenController(IAlmacen almacen, IMapper mapper)
        {
            _almacen = almacen;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _almacen.All();
            return Ok(_mapper.Map<IEnumerable<AlmacenDTOs>>(data));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var entity = await _almacen.ObtenerId(id);

            if (entity == null)
                return NotFound("Almacén no encontrado");

            return Ok(_mapper.Map<AlmacenDTOs>(entity));
        }

        // 👉 almacén más cercano por ciudad
        [HttpGet("ciudad/{ciudad}")]
        public async Task<IActionResult> GetMasCercano(string ciudad)
        {
            var entity = await _almacen.ObtenerMasCercano(ciudad);

            if (entity == null)
                return NotFound("No hay almacenes en esa ciudad");

            return Ok(_mapper.Map<AlmacenDTOs>(entity));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AlmacenDTOs dto)
        {
            var entity = _mapper.Map<Almacen>(dto);
            await _almacen.Crear(entity);
            return Ok(dto);
        }
    }
}
