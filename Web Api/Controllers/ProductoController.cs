using Aplication.DTos;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        private readonly IProducto _producto;
        private readonly IMapper _mapper;

        public ProductoController(IProducto producto, IMapper mapper)
        {
            _producto = producto;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var productos = await _producto.All();
            return Ok(_mapper.Map<IEnumerable<ProductoDTOs>>(productos));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var prod = await _producto.ObtenerId(id);
            if (prod == null)
                return NotFound();

            return Ok(_mapper.Map<ProductoDTOs>(prod));
        }

        [HttpGet("{id}/stock/{cantidad}")]
        public async Task<IActionResult> VerificarStock(Guid id, int cantidad)
        {
            var ok = await _producto.VerificarStock(id, cantidad);
            return Ok(ok);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProductoDTOs dto)
        {
            var entidad = _mapper.Map<Producto>(dto);
            await _producto.Crear(entidad);
            return Ok(dto);
        }
    }
}
